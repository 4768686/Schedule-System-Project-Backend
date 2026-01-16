// SelectCourseService.cs
using Interface;
using Microsoft.Extensions.Logging;
using Model.Dto.Relation;
using Model.Dto.SelectCourse;
using Model.Dto.Selection;
using Model.Entitys;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Service
{
    public class SelectCourseService : ISelectCourseService
    {
        private readonly ISqlSugarClient _db;
        private readonly ILogger<SelectCourseService> _logger;

        public SelectCourseService(ISqlSugarClient db, ILogger<SelectCourseService> logger)
        {
            _db = db;
            _logger = logger;
        }

        private (string Year, string Semester) GetCurrentSemester()
        {
            try
            {
                var now = DateTime.Now;

                // 查找当前有效的选课轮次
                var currentSelection = _db.Queryable<Selection>()
                    .Where(s => s.BeginTime <= now && s.EndTime >= now)
                    .OrderByDescending(s => s.BeginTime) // 如果有多个，取最新的
                    .First();

                if (currentSelection != null)
                {
                    return (currentSelection.Year.ToString(), currentSelection.Semester.ToString());
                }

                // 如果没有当前有效的选课轮次，查找最近的未来轮次
                var upcomingSelection = _db.Queryable<Selection>()
                    .Where(s => s.BeginTime > now)
                    .OrderBy(s => s.BeginTime) // 取最近的未来轮次
                    .First();

                if (upcomingSelection != null)
                {
                    return (upcomingSelection.Year.ToString(), upcomingSelection.Semester.ToString());
                }

                // 如果没有未来轮次，查找最近的过去轮次
                var pastSelection = _db.Queryable<Selection>()
                    .Where(s => s.EndTime < now)
                    .OrderByDescending(s => s.EndTime) // 取最近的过去轮次
                    .First();

                if (pastSelection != null)
                {
                    return (pastSelection.Year.ToString(), pastSelection.Semester.ToString());
                }

                // 如果没有任何选课轮次，返回默认值
                _logger.LogWarning("未找到任何选课轮次，使用默认学期值");
                return ("2025", "0");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取当前学期失败，使用默认值");
                return ("2025", "0"); // 默认值作为后备
            }
        }

        public async Task<List<SelectionRoundDto>> GetAvailableSelectionRounds(string studentId)
        {
            // 获取学生专业
            var majorId = await _db.Queryable<Student>()
                .Where(s => s.Id == studentId)
                .Select(s => s.MajorId)
                .FirstAsync();

            if (string.IsNullOrEmpty(majorId))
                return new List<SelectionRoundDto>();

            var now = DateTime.Now;

            return await _db.Queryable<Selection>()
                .InnerJoin<SelectionMajor>((s, sm) => s.SelectionId == sm.SelectionId)
                .Where((s, sm) => sm.MajorId == majorId)
                .Where(s => s.BeginTime <= now && s.EndTime >= now)
                .Select(s => new SelectionRoundDto
                {
                    SelectionId = s.SelectionId,
                    Information = s.Information,
                    BeginTime = s.BeginTime,
                    EndTime = s.EndTime,
                    IsActive = true,
                    Type = s.Type,
                    Semester = s.Semester,
                    Year = s.Year
                })
                .ToListAsync();
        }

        public async Task<List<SelectCourseDto>> GetStudentCourses(string studentId, string selectionId = null)
        {
            var (currentYear, currentSemester) = GetCurrentSemester();

            // 获取学生选课记录
            var query = _db.Queryable<StudentCourse>()
                .Where(sc => sc.StudentId == studentId);

            // 如果指定了选课轮次，则只查询该轮次的课程
            if (!string.IsNullOrEmpty(selectionId))
            {
                var selectionCourseIds = await _db.Queryable<SelectionCourse>()
                    .Where(sc => sc.SelectionId == selectionId)
                    .Select(sc => sc.CourseId)
                    .ToListAsync();

                query = query.Where(sc => selectionCourseIds.Contains(sc.CourseId));
            }

            var studentCourses = await query.ToListAsync();

            var result = new List<SelectCourseDto>();

            foreach (var sc in studentCourses)
            {
                if (sc.ClassId == "0" || sc.Status == "N")
                {
                    // 未选择班级的课程
                    var course = await _db.Queryable<Course>()
                        .Where(c => c.CourseId == sc.CourseId)
                        .FirstAsync();

                    result.Add(new SelectCourseDto
                    {
                        CourseId = sc.CourseId,
                        ClassId = sc.ClassId,
                        CourseName = course?.Name,
                        TeacherName = null,
                        Location = null,
                        TimeSlotInfo = null,
                        Status = sc.Status,
                        SelectedCount = 0,
                        Capacity = 0
                    });
                }
                else
                {
                    // 已选择班级的课程
                    var classInfo = await _db.Queryable<Class>()
                        .Where(c => c.ClassId == sc.ClassId &&
                                   c.CourseId == sc.CourseId &&
                                   c.Year.ToString() == currentYear &&
                                   c.Semester.ToString() == currentSemester)
                        .LeftJoin<Course>((c, course) => c.CourseId == course.CourseId)
                        .LeftJoin<Teaches>((c, course, tch) =>
                            tch.ClassId == c.ClassId &&
                            tch.CourseId == c.CourseId &&
                            tch.Year.ToString() == currentYear &&
                            tch.Semester.ToString() == currentSemester)
                        .LeftJoin<Teacher>((c, course, tch, t) => tch.TeacherId == t.TeacherId)
                        .LeftJoin<Class_Classroom>((c, course, tch, t, ccr) =>
                            ccr.ClassId == c.ClassId &&
                            ccr.CourseId == c.CourseId &&
                            ccr.Year.ToString() == currentYear &&
                            ccr.Semester.ToString() == currentSemester)
                        .LeftJoin<Classroom>((c, course, tch, t, ccr, cr) => ccr.ClassroomId == cr.ClassroomId)
                        .LeftJoin<Building>((c, course, tch, t, ccr, cr, b) => cr.BuildingId == b.BuildingId)
                        .LeftJoin<Campus>((c, course, tch, t, ccr, cr, b, campus) => b.CId == campus.CId)
                        .Select((c, course, tch, t, ccr, cr, b, campus) => new
                        {
                            CourseName = course.Name,
                            TeacherName = t.TeacherName,
                            Location = campus.Name + "-" + b.Name + "-" + cr.RoomNumber,
                            Capacity = c.Capacity
                        })
                        .FirstAsync();

                    var selectedCount = await _db.Queryable<StudentCourse>()
                        .Where(s => s.CourseId == sc.CourseId &&
                                   s.ClassId == sc.ClassId &&
                                   (s.Status == "P" || s.Status == "C"))
                        .CountAsync();

                    var timeSlotInfo = await GetClassTimeSlots(sc.CourseId, sc.ClassId, currentYear, currentSemester);

                    result.Add(new SelectCourseDto
                    {
                        CourseId = sc.CourseId,
                        ClassId = sc.ClassId,
                        CourseName = classInfo?.CourseName,
                        TeacherName = classInfo?.TeacherName,
                        Location = classInfo?.Location,
                        TimeSlotInfo = timeSlotInfo,
                        Status = sc.Status,
                        SelectedCount = selectedCount,
                        Capacity = classInfo?.Capacity ?? 0
                    });
                }
            }

            return result;
        }

        public async Task<List<SelectCourseDto>> GetAvailableCourses(string studentId, string selectionId)
        {
            // 获取学生已选课程ID
            var selectedCourseIds = await _db.Queryable<StudentCourse>()
                .Where(sc => sc.StudentId == studentId)
                .Select(sc => sc.CourseId)
                .ToListAsync();

            // 获取选课轮次对应的课程ID
            var selectionCourseIds = await _db.Queryable<SelectionCourse>()
                .Where(sc => sc.SelectionId == selectionId)
                .Select(sc => sc.CourseId)
                .ToListAsync();

            var (currentYear, currentSemester) = GetCurrentSemester();

            return await _db.Queryable<Course>()
                .Where(c => !selectedCourseIds.Contains(c.CourseId) && selectionCourseIds.Contains(c.CourseId))
                .Select(c => new SelectCourseDto
                {
                    CourseId = c.CourseId,
                    ClassId = "0", // 默认未选择班级
                    CourseName = c.Name,
                    TeacherName = null,
                    Location = null,
                    TimeSlotInfo = null,
                    Status = "N",
                    SelectedCount = 0,
                    Capacity = 0
                })
                .ToListAsync();
        }

        public async Task<List<ClassInfoDto>> GetClassesByCourse(string courseId, string studentId)
        {
            var (currentYear, currentSemester) = GetCurrentSemester();

            var classes = await _db.Queryable<Class>()
                .Where(c => c.CourseId == courseId &&
                          c.Year.ToString() == currentYear &&
                          c.Semester.ToString() == currentSemester)
                .InnerJoin<Course>((c, course) => c.CourseId == course.CourseId)
                .LeftJoin<Teaches>((c, course, tch) =>
                    tch.ClassId == c.ClassId &&
                    tch.CourseId == c.CourseId &&
                    tch.Year.ToString() == currentYear &&
                    tch.Semester.ToString() == currentSemester)
                .LeftJoin<Teacher>((c, course, tch, t) => tch.TeacherId == t.TeacherId)
                .LeftJoin<Class_Classroom>((c, course, tch, t, ccr) =>
                    ccr.ClassId == c.ClassId &&
                    ccr.CourseId == c.CourseId &&
                    ccr.Year.ToString() == currentYear &&
                    ccr.Semester.ToString() == currentSemester)
                .LeftJoin<Classroom>((c, course, tch, t, ccr, cr) => ccr.ClassroomId == cr.ClassroomId)
                .LeftJoin<Building>((c, course, tch, t, ccr, cr, b) => cr.BuildingId == b.BuildingId)
                .LeftJoin<Campus>((c, course, tch, t, ccr, cr, b, campus) => b.CId == campus.CId)
                .Select((c, course, tch, t, ccr, cr, b, campus) => new ClassInfoDto
                {
                    CourseId = c.CourseId,
                    ClassId = c.ClassId,
                    CourseName = course.Name,
                    TeacherName = t.TeacherName,
                    Location = campus.Name + "-" + b.Name + "-" + cr.RoomNumber,
                    SelectedCount = SqlFunc.Subqueryable<StudentCourse>()
                        .Where(sc => sc.ClassId == c.ClassId &&
                                   sc.CourseId == c.CourseId &&
                                   (sc.Status == "P" || sc.Status == "C"))
                        .Count(),
                    Capacity = c.Capacity
                })
                .ToListAsync();

            // 为每个班级添加时间段信息
            foreach (var classInfo in classes)
            {
                classInfo.TimeSlotInfo = await GetClassTimeSlots(classInfo.CourseId, classInfo.ClassId, currentYear, currentSemester);
            }

            return classes;
        }

        public async Task<bool> AddCourse(string studentId, string courseId, string selectionId)
        {
            // 检查是否已添加
            var exists = await _db.Queryable<StudentCourse>()
                .Where(sc => sc.StudentId == studentId && sc.CourseId == courseId)
                .AnyAsync();

            if (exists) return true;

            return await _db.Insertable(new StudentCourse
            {
                StudentId = studentId,
                CourseId = courseId,
                ClassId = "0", // 默认未选择班级
                Status = "N"   // 未选择状态
            }).ExecuteCommandIdentityIntoEntityAsync();
        }
        public async Task<bool> SelectClass(string studentId, string courseId, string classId)
        {
            _logger.LogInformation($"SelectClass called with studentId: {studentId}, courseId: {courseId}, classId: {classId}");
            var (currentYear, currentSemester) = GetCurrentSemester();

            // 检查时间冲突
            var timeConflict = await CheckTimeConflict(studentId, courseId, classId, currentYear, currentSemester);
            if (timeConflict)
            {
                _logger.LogWarning($"时间冲突 detected for student {studentId}, course {courseId}, class {classId}");
                throw new Exception("该班级上课时间与已选课程冲突，请选择其他班级");
            }

            // 检查班级容量
            var classInfo = await _db.Queryable<Class>()
                .Where(c => c.ClassId == classId &&
                           c.CourseId == courseId &&
                           c.Year.ToString() == currentYear &&
                           c.Semester.ToString() == currentSemester)
                .Select(c => new { c.Capacity })
                .FirstAsync();

            if (classInfo == null)
            {
                _logger.LogWarning($"Class not found: course {courseId}, class {classId}");
                return false;
            }

            var currentCount = await _db.Queryable<StudentCourse>()
                .Where(sc => sc.ClassId == classId &&
                           sc.CourseId == courseId &&
                           (sc.Status == "P" || sc.Status == "C"))
                .CountAsync();

            if (currentCount >= classInfo.Capacity)
            {
                _logger.LogWarning($"Class full: course {courseId}, class {classId}, capacity {classInfo.Capacity}, current {currentCount}");
                throw new Exception("该班级已满，请选择其他班级");
            }

            // 检查是否已存在记录
            var existingRecord = await _db.Queryable<StudentCourse>()
                .Where(sc => sc.StudentId == studentId && sc.CourseId == courseId)
                .FirstAsync();

            if (existingRecord != null)
            {
                _logger.LogInformation($"Updating existing record: StudentId={studentId}, CourseId={courseId}, NewClassId={classId}");
                // 更新现有记录
                existingRecord.ClassId = classId;
                existingRecord.Status = "P";
                var result = await _db.Updateable(existingRecord).ExecuteCommandAsync() > 0;

                if (result)
                    _logger.LogInformation($"Successfully updated record for student {studentId}, course {courseId}, class {classId}");
                else
                    _logger.LogError($"Failed to update record for student {studentId}, course {courseId}, class {classId}");

                return result;
            }
            else
            {
                _logger.LogInformation($"Inserting new record: StudentId={studentId}, CourseId={courseId}, ClassId={classId}");
                // 插入新记录
                var result = await _db.Insertable(new StudentCourse
                {
                    StudentId = studentId,
                    CourseId = courseId,
                    ClassId = classId,
                    Status = "P"
                }).ExecuteCommandAsync() > 0;

                if (result)
                    _logger.LogInformation($"Successfully inserted record for student {studentId}, course {courseId}, class {classId}");
                else
                    _logger.LogError($"Failed to insert record for student {studentId}, course {courseId}, class {classId}");

                return result;
            }
        }

        // 检查时间冲突的方法
        private async Task<bool> CheckTimeConflict(string studentId, string newCourseId, string newClassId, string year, string semester)
        {
            try
            {
                // 获取新班级的时间段信息
                var newClassTimeSlots = await GetClassTimeSlotIds(newCourseId, newClassId, year, semester);
                if (newClassTimeSlots == null || !newClassTimeSlots.Any())
                    return false;

                // 获取学生已选课程（包括预选择和已选择状态）
                var selectedCourses = await _db.Queryable<StudentCourse>()
                    .Where(sc => sc.StudentId == studentId &&
                               (sc.Status == "P" || sc.Status == "C") &&
                               sc.CourseId != newCourseId) // 排除当前课程的其他班级
                    .ToListAsync();

                foreach (var course in selectedCourses)
                {
                    // 获取已选课程的时间段信息
                    var existingTimeSlots = await GetClassTimeSlotIds(course.CourseId, course.ClassId, year, semester);

                    // 检查是否有重叠的时间段
                    if (existingTimeSlots != null && existingTimeSlots.Any() &&
                        newClassTimeSlots.Any(newSlot => existingTimeSlots.Contains(newSlot)))
                    {
                        return true; // 存在时间冲突
                    }
                }

                return false; // 没有时间冲突
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "检查时间冲突时发生错误");
                return false;
            }
        }

        // 获取班级的时间段ID列表
        private async Task<List<int>> GetClassTimeSlotIds(string courseId, string classId, string year, string semester)
        {
            try
            {
                // 获取第一周的时间段ID字符串
                var week1TimeSlotsStr = await _db.Queryable<Class_Time>()
                    .Where(ct => ct.CourseId == courseId &&
                                 ct.ClassId == classId &&
                                 ct.Year.ToString() == year &&
                                 ct.Semester.ToString() == semester)
                    .Select(ct => ct.Week1)
                    .FirstAsync();

                if (string.IsNullOrEmpty(week1TimeSlotsStr))
                    return null;

                // 分割字符串得到TimeSlotId数组
                return week1TimeSlotsStr.Split(',')
                    .Select(idStr => idStr.Trim())
                    .Where(idStr => !string.IsNullOrEmpty(idStr))
                    .Select(idStr => int.Parse(idStr))
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取班级时间段ID列表失败");
                return null;
            }
        }

        public async Task<bool> RemoveCourse(string studentId, string courseId)
        {
            return await _db.Deleteable<StudentCourse>()
                .Where(sc => sc.StudentId == studentId && sc.CourseId == courseId)
                .ExecuteCommandAsync() > 0;
        }

        public async Task<bool> SaveCourses(string studentId)
        {
            var (currentYear, currentSemester) = GetCurrentSemester();

            // 获取所有预选课程
            var pendingCourses = await _db.Queryable<StudentCourse>()
                .Where(sc => sc.StudentId == studentId && sc.Status == "P")
                .ToListAsync();

            foreach (var course in pendingCourses)
            {
                // 再次检查容量
                var classInfo = await _db.Queryable<Class>()
                    .Where(c => c.ClassId == course.ClassId &&
                               c.CourseId == course.CourseId &&
                               c.Year.ToString() == currentYear &&
                               c.Semester.ToString() == currentSemester)
                    .Select(c => new { c.Capacity })
                    .FirstAsync();

                if (classInfo == null) continue;

                var currentCount = await _db.Queryable<StudentCourse>()
                    .Where(sc => sc.ClassId == course.ClassId &&
                              sc.CourseId == course.CourseId &&
                              (sc.Status == "P" || sc.Status == "C"))
                    .CountAsync();

                if (currentCount > classInfo.Capacity)
                {
                    // 容量已满，重置为未选择状态
                    await _db.Updateable<StudentCourse>()
                        .SetColumns(sc => new StudentCourse
                        {
                            ClassId = "0",
                            Status = "N"
                        })
                        .Where(sc => sc.StudentId == studentId &&
                                  sc.CourseId == course.CourseId)
                        .ExecuteCommandAsync();

                    throw new Exception($"课程 {course.CourseId} 班级 {course.ClassId} 已满，请重新选择");
                }
            }

            // 更新状态为已选择
            return await _db.Updateable<StudentCourse>()
                .SetColumns(sc => sc.Status == "C")
                .Where(sc => sc.StudentId == studentId && sc.Status == "P")
                .ExecuteCommandAsync() > 0;
        }

        // 获取班级的时间段信息
        private async Task<string> GetClassTimeSlots(string courseId, string classId, string year, string semester)
        {
            try
            {
                // 获取第一周的时间段ID字符串
                var week1TimeSlotsStr = await _db.Queryable<Class_Time>()
                    .Where(ct => ct.CourseId == courseId &&
                                 ct.ClassId == classId &&
                                 ct.Year.ToString() == year &&
                                 ct.Semester.ToString() == semester)
                    .Select(ct => ct.Week1)
                    .FirstAsync();

                if (string.IsNullOrEmpty(week1TimeSlotsStr))
                    return null;

                // 分割字符串得到TimeSlotId数组
                var timeSlotIds = week1TimeSlotsStr.Split(',')
                    .Select(idStr => idStr.Trim())
                    .Where(idStr => !string.IsNullOrEmpty(idStr))
                    .Select(idStr => int.Parse(idStr))
                    .ToList();

                // 根据TimeSlotId获取时间段信息
                var timeSlots = await _db.Queryable<TimeSlot>()
                    .Where(ts => timeSlotIds.Contains(int.Parse(ts.TimeSlotId)))
                    .Select(ts => new
                    {
                        TimeSlotId = int.Parse(ts.TimeSlotId),
                        Day = ts.Day,
                        StartTime = ts.StartTime,
                        EndTime = ts.EndTime
                    })
                    .ToListAsync();

                // 将时间段按星期几分组
                var groupedByDay = timeSlots.GroupBy(ts => ts.Day)
                    .OrderBy(g => g.Key)
                    .Select(g =>
                    {
                        var dayOfWeek = g.Key;
                        var dayName = GetDayName(dayOfWeek.ToString());

                        // 获取该天的所有节次
                        var sections = g.Select(ts =>
                        {
                            // 计算节次：TimeSlotId对12取模+1
                            var section = (ts.TimeSlotId % 12) + 1;
                            return section;
                        }).OrderBy(s => s).ToList();

                        // 合并连续节次
                        var sectionStr = MergeSections(sections);
                        return $"{dayName} {sectionStr}";
                    });

                return string.Join(" ", groupedByDay);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取班级时间段信息失败");
                return null;
            }
        }

        // 根据数字获取星期几
        private string GetDayName(string dayOfWeek)
        {
            return dayOfWeek switch
            {
                "0" => "周一",
                "1" => "周二",
                "2" => "周三",
                "3" => "周四",
                "4" => "周五",
                "5" => "周六",
                "6" => "周日",
                _ => throw new ArgumentException("Invalid day of week")
            };
        }

        // 合并连续节次
        private string MergeSections(List<int> sections)
        {
            if (sections == null || sections.Count == 0)
                return string.Empty;

            sections.Sort();
            var result = new List<string>();
            var start = sections[0];
            var end = sections[0];

            for (int i = 1; i < sections.Count; i++)
            {
                if (sections[i] == end + 1)
                {
                    end = sections[i];
                }
                else
                {
                    if (start == end)
                        result.Add($"第{start}节");
                    else
                        result.Add($"第{start}-{end}节");

                    start = end = sections[i];
                }
            }

            if (start == end)
                result.Add($"第{start}节");
            else
                result.Add($"第{start}-{end}节");

            return string.Join("、", result);
        }
    }
}