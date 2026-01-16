using Interface;
using Model.Dto.WeeklyCourse;
using Model.Entitys;
using Model.Other;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Service
{
    public class WeeklyCourseService : IWeeklyCourseService
    {
        private readonly ISqlSugarClient _db;

        public WeeklyCourseService(ISqlSugarClient db)
        {
            _db = db;
        }

        /// <summary>
        /// 获取通用周课表
        /// </summary>
        public async Task<ApiResult> GetWeeklyScheduleAsync(WeeklyScheduleSearchParams searchParams)
        {
            try
            {
                Console.WriteLine($"开始获取周课表，用户类型: {searchParams.userType}, 用户ID: {searchParams.userId}");

                if (searchParams.userType == "student" || searchParams.userType == "3")
                {
                    return await GetStudentScheduleAsync(searchParams);
                }
                else if (searchParams.userType == "teacher" || searchParams.userType == "2")
                {
                    return await GetTeacherScheduleAsync(searchParams);
                }
                else if (searchParams.userType == "admin" || searchParams.userType == "0")
                {
                    return await GetAdminWeeklyScheduleAsync(searchParams);
                }
                else
                {
                    return ResultHelper.Error("无效的用户类型，请使用: student(3), teacher(2) 或 admin(0)");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"获取周课表异常: {ex.Message}, 堆栈: {ex.StackTrace}");
                return ResultHelper.Error($"获取周课表失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 获取学生课表
        /// </summary>
        public async Task<ApiResult> GetStudentScheduleAsync(WeeklyScheduleSearchParams searchParams)
        {
            try
            {
                Console.WriteLine($"开始获取学生课表，学生ID: {searchParams.userId}, 学年: {searchParams.year}, 学期: {searchParams.semester}");

                // 获取学生所选课程ID
                var studentCourses = await _db.Queryable<Takes>()
                    .Where(t => t.StudentId == searchParams.userId)
                    .Where(t => t.Year.ToString() == searchParams.year)
                    .Where(t => t.Semester.ToString() == searchParams.semester)
                    .Select(t => new { t.CourseId, t.ClassId })
                    .ToListAsync();

                Console.WriteLine($"学生 {searchParams.userId} 选了 {studentCourses.Count} 门课程");

                if (!studentCourses.Any())
                {
                    Console.WriteLine("学生未选择任何课程");
                    return ResultHelper.Success(new { Schedule = new List<WeeklyScheduleItem>(), CourseDetails = new List<CourseDetailDto>() });
                }

                // 获取课程详细信息
                var courseQuery = _db.Queryable<Class>()
                    .InnerJoin<Course>((c, course) => c.CourseId == course.CourseId)
                    .LeftJoin<Teaches>((c, course, teach) => c.CourseId == teach.CourseId && c.ClassId == teach.ClassId && c.Semester == teach.Semester && c.Year == teach.Year)
                    .LeftJoin<Teacher>((c, course, teach, teacher) => teach.TeacherId == teacher.TeacherId)
                    .LeftJoin<Class_Classroom>((c, course, teach, teacher, cc) => c.CourseId == cc.CourseId && c.ClassId == cc.ClassId && c.Semester == cc.Semester && c.Year == cc.Year)
                    .LeftJoin<Classroom>((c, course, teach, teacher, cc, cr) => cc.ClassroomId == cr.ClassroomId)
                    .LeftJoin<Building>((c, course, teach, teacher, cc, cr, b) => cr.BuildingId == b.BuildingId)
                    .LeftJoin<Campus>((c, course, teach, teacher, cc, cr, b, campus) => b.CId == campus.CId)
                    .LeftJoin<Class_Time>((c, course, teach, teacher, cc, cr, b, campus, ct) =>
                        c.CourseId == ct.CourseId && c.ClassId == ct.ClassId && c.Semester == ct.Semester && c.Year == ct.Year)
                    .Where((c, course, teach, teacher, cc, cr, b, campus, ct) => c.Year == searchParams.year && c.Semester == searchParams.semester)
                    .Where((c, course, teach, teacher, cc, cr, b, campus, ct) =>
                        studentCourses.Any(sc => sc.CourseId == c.CourseId && sc.ClassId == c.ClassId));

                // 应用周次筛选 - 基于Course表的起始周和结束周
                if (searchParams.week.HasValue && searchParams.week > 0)
                {
                    int week = searchParams.week.Value;
                    courseQuery = courseQuery.Where((c, course, teach, teacher, cc, cr, b, campus, ct) =>
                        course.CourseBeginWeek <= week && course.CourseEndWeek >= week);
                    Console.WriteLine($"应用周次筛选: 第{week}周");
                }

                var courseList = await courseQuery
                    .Select((c, course, teach, teacher, cc, cr, b, campus, ct) => new CourseInfoDto
                    {
                        CourseId = c.CourseId,
                        CourseName = course.Name,
                        ClassId = c.ClassId,
                        ClassName = c.Name,
                        TeacherName = teacher.TeacherName,
                        ClassroomId = cr.ClassroomId,
                        RoomNumber = cr.RoomNumber,
                        BuildingName = b.Name,
                        CampusName = campus.Name,
                        Semester = c.Semester,
                        Year = c.Year,
                        WeekData = ct,
                        // 课程详细信息
                        IsSelect = course.IsSelect,
                        IsExam = course.IsExam,
                        Credits = course.Credits,
                        Information = course.Information,
                        CourseBeginWeek = course.CourseBeginWeek,
                        CourseEndWeek = course.CourseEndWeek
                    })
                    .ToListAsync();

                Console.WriteLine($"查询到 {courseList.Count} 条课程信息");

                // 获取所有时间段信息
                var timeSlots = await _db.Queryable<TimeSlot>()
                    .OrderBy(ts => ts.TimeSlotId)
                    .ToListAsync();

                Console.WriteLine($"获取到 {timeSlots.Count} 个时间段信息");

                // 处理课程时间段信息
                var result = ProcessCourseSchedule(courseList, timeSlots, searchParams.week);

                // 获取课程详细信息（去重）
                var courseDetails = courseList
                    .GroupBy(c => c.CourseId)
                    .Select(g => g.First())
                    .Select(c => new CourseDetailDto
                    {
                        CourseId = c.CourseId,
                        CourseName = c.CourseName,
                        CourseType = c.IsSelect == "Y" ? "选修" : "必修",
                        AssessmentType = c.IsExam == "Y" ? "考试" : "考察",
                        Credits = c.Credits,
                        Information = c.Information
                    })
                    .ToList();

                Console.WriteLine($"处理完成，生成 {result.Count} 个课表项, {courseDetails.Count} 条课程详情");
                return ResultHelper.Success(new { Schedule = result, CourseDetails = courseDetails });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"获取学生课表异常: {ex.Message}, 堆栈: {ex.StackTrace}");
                return ResultHelper.Error($"获取学生课表失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 获取教师课表
        /// </summary>
        public async Task<ApiResult> GetTeacherScheduleAsync(WeeklyScheduleSearchParams searchParams)
        {
            try
            {
                Console.WriteLine($"开始获取教师课表，教师ID: {searchParams.userId}, 学年: {searchParams.year}, 学期: {searchParams.semester}");

                // 获取教师所教课程
                var teacherCourses = await _db.Queryable<Teaches>()
                    .Where(t => t.TeacherId == searchParams.userId)
                    .Where(t => t.Year == searchParams.year)
                    .Where(t => t.Semester == searchParams.semester)
                    .Select(t => new { t.CourseId, t.ClassId })
                    .ToListAsync();

                Console.WriteLine($"教师 {searchParams.userId} 教授 {teacherCourses.Count} 门课程");

                if (!teacherCourses.Any())
                {
                    Console.WriteLine("教师未教授任何课程");
                    return ResultHelper.Success(new { Schedule = new List<WeeklyScheduleItem>(), CourseDetails = new List<CourseDetailDto>() });
                }

                // 获取课程详细信息
                var courseQuery = _db.Queryable<Class>()
                    .InnerJoin<Course>((c, course) => c.CourseId == course.CourseId)
                    .LeftJoin<Teaches>((c, course, teach) => c.CourseId == teach.CourseId && c.ClassId == teach.ClassId && c.Semester == teach.Semester && c.Year == teach.Year)
                    .LeftJoin<Teacher>((c, course, teach, teacher) => teach.TeacherId == teacher.TeacherId)
                    .LeftJoin<Class_Classroom>((c, course, teach, teacher, cc) => c.CourseId == cc.CourseId && c.ClassId == cc.ClassId && c.Semester == cc.Semester && c.Year == cc.Year)
                    .LeftJoin<Classroom>((c, course, teach, teacher, cc, cr) => cc.ClassroomId == cr.ClassroomId)
                    .LeftJoin<Building>((c, course, teach, teacher, cc, cr, b) => cr.BuildingId == b.BuildingId)
                    .LeftJoin<Campus>((c, course, teach, teacher, cc, cr, b, campus) => b.CId == campus.CId)
                    .LeftJoin<Class_Time>((c, course, teach, teacher, cc, cr, b, campus, ct) =>
                        c.CourseId == ct.CourseId && c.ClassId == ct.ClassId && c.Semester == ct.Semester && c.Year == ct.Year)
                    .Where((c, course, teach, teacher, cc, cr, b, campus, ct) => c.Year == searchParams.year && c.Semester == searchParams.semester)
                    .Where((c, course, teach, teacher, cc, cr, b, campus, ct) =>
                        teacherCourses.Any(tc => tc.CourseId == c.CourseId && tc.ClassId == c.ClassId));

                // 应用周次筛选 - 基于Course表的起始周和结束周
                if (searchParams.week.HasValue && searchParams.week > 0)
                {
                    int week = searchParams.week.Value;
                    courseQuery = courseQuery.Where((c, course, teach, teacher, cc, cr, b, campus, ct) =>
                        course.CourseBeginWeek <= week && course.CourseEndWeek >= week);
                    Console.WriteLine($"应用周次筛选: 第{week}周");
                }

                var courseList = await courseQuery
                    .Select((c, course, teach, teacher, cc, cr, b, campus, ct) => new CourseInfoDto
                    {
                        CourseId = c.CourseId,
                        CourseName = course.Name,
                        ClassId = c.ClassId,
                        ClassName = c.Name,
                        TeacherName = teacher.TeacherName,
                        ClassroomId = cr.ClassroomId,
                        RoomNumber = cr.RoomNumber,
                        BuildingName = b.Name,
                        CampusName = campus.Name,
                        Semester = c.Semester,
                        Year = c.Year,
                        WeekData = ct,
                        StudentCount = SqlFunc.Subqueryable<Takes>()
                            .Where(st => st.CourseId == c.CourseId && st.ClassId == c.ClassId &&
                                        st.Semester.ToString() == c.Semester && st.Year.ToString() == c.Year)
                            .Count(),
                        // 课程详细信息
                        IsSelect = course.IsSelect,
                        IsExam = course.IsExam,
                        Credits = course.Credits,
                        Information = course.Information,
                        CourseBeginWeek = course.CourseBeginWeek,
                        CourseEndWeek = course.CourseEndWeek
                    })
                    .ToListAsync();

                Console.WriteLine($"查询到 {courseList.Count} 条课程信息");

                // 获取所有时间段信息
                var timeSlots = await _db.Queryable<TimeSlot>()
                    .OrderBy(ts => ts.TimeSlotId)
                    .ToListAsync();

                Console.WriteLine($"获取到 {timeSlots.Count} 个时间段信息");

                // 处理课程时间段信息
                var result = ProcessCourseSchedule(courseList, timeSlots, searchParams.week);

                // 获取课程详细信息（去重）
                var courseDetails = courseList
                    .GroupBy(c => c.CourseId)
                    .Select(g => g.First())
                    .Select(c => new CourseDetailDto
                    {
                        CourseId = c.CourseId,
                        CourseName = c.CourseName,
                        CourseType = c.IsSelect == "Y" ? "选修" : "必修",
                        AssessmentType = c.IsExam == "Y" ? "考试" : "考察",
                        Credits = c.Credits,
                        Information = c.Information
                    })
                    .ToList();

                Console.WriteLine($"处理完成，生成 {result.Count} 个课表项, {courseDetails.Count} 条课程详情");
                return ResultHelper.Success(new { Schedule = result, CourseDetails = courseDetails });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"获取教师课表异常: {ex.Message}, 堆栈: {ex.StackTrace}");
                return ResultHelper.Error($"获取教师课表失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 获取管理员课表
        /// </summary>
        public async Task<ApiResult> GetAdminWeeklyScheduleAsync(WeeklyScheduleSearchParams searchParams)
        {
            try
            {
                Console.WriteLine($"开始获取管理员课表，学年: {searchParams.year}, 学期: {searchParams.semester}");

                // 获取所有课程
                var courseQuery = _db.Queryable<Class>()
                    .InnerJoin<Course>((c, course) => c.CourseId == course.CourseId)
                    .LeftJoin<Teaches>((c, course, teach) => c.CourseId == teach.CourseId && c.ClassId == teach.ClassId && c.Semester == teach.Semester && c.Year == teach.Year)
                    .LeftJoin<Teacher>((c, course, teach, teacher) => teach.TeacherId == teacher.TeacherId)
                    .LeftJoin<Class_Classroom>((c, course, teach, teacher, cc) => c.CourseId == cc.CourseId && c.ClassId == cc.ClassId && c.Semester == cc.Semester && c.Year == cc.Year)
                    .LeftJoin<Classroom>((c, course, teach, teacher, cc, cr) => cc.ClassroomId == cr.ClassroomId)
                    .LeftJoin<Building>((c, course, teach, teacher, cc, cr, b) => cr.BuildingId == b.BuildingId)
                    .LeftJoin<Campus>((c, course, teach, teacher, cc, cr, b, campus) => b.CId == campus.CId)
                    .LeftJoin<Class_Time>((c, course, teach, teacher, cc, cr, b, campus, ct) =>
                        c.CourseId == ct.CourseId && c.ClassId == ct.ClassId && c.Semester == ct.Semester && c.Year == ct.Year)
                    .Where((c, course, teach, teacher, cc, cr, b, campus, ct) => c.Year == searchParams.year && c.Semester == searchParams.semester);

                // 应用周次筛选 - 基于Course表的起始周和结束周
                if (searchParams.week.HasValue && searchParams.week > 0)
                {
                    int week = searchParams.week.Value;
                    courseQuery = courseQuery.Where((c, course, teach, teacher, cc, cr, b, campus, ct) =>
                        course.CourseBeginWeek <= week && course.CourseEndWeek >= week);
                    Console.WriteLine($"应用周次筛选: 第{week}周");
                }

                var courseList = await courseQuery
                    .Select((c, course, teach, teacher, cc, cr, b, campus, ct) => new CourseInfoDto
                    {
                        CourseId = c.CourseId,
                        CourseName = course.Name,
                        ClassId = c.ClassId,
                        ClassName = c.Name,
                        TeacherName = teacher.TeacherName,
                        ClassroomId = cr.ClassroomId,
                        RoomNumber = cr.RoomNumber,
                        BuildingName = b.Name,
                        CampusName = campus.Name,
                        Semester = c.Semester,
                        Year = c.Year,
                        WeekData = ct,
                        StudentCount = SqlFunc.Subqueryable<Takes>()
                            .Where(st => st.CourseId == c.CourseId && st.ClassId == c.ClassId &&
                                        st.Semester.ToString() == c.Semester && st.Year.ToString() == c.Year)
                            .Count(),
                        // 课程详细信息
                        IsSelect = course.IsSelect,
                        IsExam = course.IsExam,
                        Credits = course.Credits,
                        Information = course.Information,
                        CourseBeginWeek = course.CourseBeginWeek,
                        CourseEndWeek = course.CourseEndWeek
                    })
                    .ToListAsync();

                Console.WriteLine($"查询到 {courseList.Count} 条课程信息");

                // 获取所有时间段信息
                var timeSlots = await _db.Queryable<TimeSlot>()
                    .OrderBy(ts => ts.TimeSlotId)
                    .ToListAsync();

                Console.WriteLine($"获取到 {timeSlots.Count} 个时间段信息");

                // 处理课程时间段信息
                var result = ProcessCourseSchedule(courseList, timeSlots, searchParams.week);

                // 获取课程详细信息（去重）
                var courseDetails = courseList
                    .GroupBy(c => c.CourseId)
                    .Select(g => g.First())
                    .Select(c => new CourseDetailDto
                    {
                        CourseId = c.CourseId,
                        CourseName = c.CourseName,
                        CourseType = c.IsSelect == "Y" ? "选修" : "必修",
                        AssessmentType = c.IsExam == "Y" ? "考试" : "考察",
                        Credits = c.Credits,
                        Information = c.Information
                    })
                    .ToList();

                // 生成统计信息
                var summary = new
                {
                    TotalCourses = result.Count,
                    TotalHours = CalculateTotalHours(result),
                    UniqueCourses = result.Select(r => r.CourseId).Distinct().Count(),
                    TotalStudents = result.Sum(r => r.StudentCount)
                };

                Console.WriteLine($"处理完成，生成 {result.Count} 个课表项，统计信息: {summary}");
                return ResultHelper.Success(new
                {
                    Schedule = result,
                    CourseDetails = courseDetails,
                    Summary = summary
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"获取管理员课表异常: {ex.Message}, 堆栈: {ex.StackTrace}");
                return ResultHelper.Error($"获取管理员课表失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 处理课程时间段信息
        /// </summary>
        private List<WeeklyScheduleItem> ProcessCourseSchedule(List<CourseInfoDto> courseList, List<TimeSlot> timeSlots, int? week)
        {
            var result = new List<WeeklyScheduleItem>();

            foreach (var course in courseList)
            {
                // 解析周次时间段数据
                var weekData = course.WeekData;
                if (weekData == null)
                {
                    Console.WriteLine($"课程 {course.CourseId}-{course.ClassId} 没有时间段数据");
                    continue;
                }

                var timeSlotIds = new List<string>();

                // 获取指定周次或所有周次的时间段
                if (week.HasValue && week > 0)
                {
                    int weekNum = week.Value;
                    // 检查周次是否在课程的有效范围内
                    if (weekNum < course.CourseBeginWeek || weekNum > course.CourseEndWeek)
                    {
                        Console.WriteLine($"课程 {course.CourseId}-{course.ClassId} 第{weekNum}周不在有效范围内({course.CourseBeginWeek}-{course.CourseEndWeek})");
                        continue;
                    }

                    var weekProperty = typeof(Class_Time).GetProperty($"Week{weekNum}");
                    if (weekProperty != null)
                    {
                        var weekValue = weekProperty.GetValue(weekData) as string;
                        if (!string.IsNullOrEmpty(weekValue))
                        {
                            timeSlotIds.AddRange(weekValue.Split(','));
                            Console.WriteLine($"课程 {course.CourseId}-{course.ClassId} 第{weekNum}周时间段: {weekValue}");
                        }
                    }
                }
                else
                {
                    // 获取所有周次的时间段（只在课程有效周次范围内）
                    for (int i = course.CourseBeginWeek; i <= course.CourseEndWeek; i++)
                    {
                        var weekProperty = typeof(Class_Time).GetProperty($"Week{i}");
                        if (weekProperty != null)
                        {
                            var weekValue = weekProperty.GetValue(weekData) as string;
                            if (!string.IsNullOrEmpty(weekValue))
                            {
                                timeSlotIds.AddRange(weekValue.Split(','));
                            }
                        }
                    }
                    Console.WriteLine($"课程 {course.CourseId}-{course.ClassId} 全学期时间段: {string.Join(",", timeSlotIds)}");
                }

                // 去重并排序时间段
                timeSlotIds = timeSlotIds
                    .Where(id => !string.IsNullOrEmpty(id))
                    .Distinct()
                    .OrderBy(id => int.Parse(id))
                    .ToList();

                if (!timeSlotIds.Any())
                {
                    Console.WriteLine($"课程 {course.CourseId}-{course.ClassId} 没有有效的时间段ID");
                    continue;
                }

                // 按天分组时间段
                var dayGroups = timeSlotIds.GroupBy(id =>
                {
                    var timeSlot = timeSlots.FirstOrDefault(ts => ts.TimeSlotId == id);
                    return timeSlot != null ? timeSlot.Day : "0";
                });

                foreach (var dayGroup in dayGroups)
                {
                    // 按连续时间段分组
                    var dayTimeSlotIds = dayGroup.Select(id => int.Parse(id)).OrderBy(id => id).ToList();
                    var timeSlotGroups = GroupConsecutiveTimeSlots(dayTimeSlotIds);

                    foreach (var group in timeSlotGroups)
                    {
                        if (!group.Any()) continue;

                        // 获取时间段信息
                        var firstSlot = timeSlots.First(ts => ts.TimeSlotId == group.First().ToString());
                        var lastSlot = timeSlots.First(ts => ts.TimeSlotId == group.Last().ToString());

                        // 计算节次范围
                        var periodRange = GetPeriodRange(group, timeSlots);

                        // 在ProcessCourseSchedule方法中，确保dayOfWeek正确映射
                        result.Add(new WeeklyScheduleItem
                        {
                            CourseId = course.CourseId,
                            CourseName = course.CourseName,
                            ClassName = course.ClassName,
                            TeacherName = course.TeacherName,
                            Classroom = $"{course.CampusName}{course.BuildingName}{course.RoomNumber}",
                            DayOfWeek = int.Parse(firstSlot.Day)+1,
                            StartTime = firstSlot.StartTime.ToString("HH:mm"),
                            EndTime = lastSlot.EndTime.ToString("HH:mm"),
                            Campus = course.CampusName,
                            Building = course.BuildingName,
                            RoomNumber = course.RoomNumber,
                            Period = periodRange,
                            WeekPattern = week.HasValue ? $"第{week.Value}周" : $"第{course.CourseBeginWeek}-{course.CourseEndWeek}周",
                            Year = course.Year,
                            Semester = course.Semester,
                            StudentCount = course.StudentCount,
                            // 课程详细信息
                            CourseType = course.IsSelect == "Y" ? "选修" : "必修",
                            AssessmentType = course.IsExam == "Y" ? "考试" : "考察",
                            Credits = course.Credits,
                            CourseInformation = course.Information
                        });

                        Console.WriteLine($"添加课表项: {course.CourseName}({course.TeacherName}) 周{firstSlot.Day} {periodRange}节 {course.CampusName}{course.BuildingName}{course.RoomNumber}");
                    }
                }
            }

            return result;
        }
        /// <summary>
        /// 将连续的时间段分组
        /// </summary>
        private List<List<int>> GroupConsecutiveTimeSlots(List<int> timeSlotIds)
        {
            var result = new List<List<int>>();
            if (!timeSlotIds.Any()) return result;

            timeSlotIds.Sort();
            var currentGroup = new List<int> { timeSlotIds[0] };

            for (int i = 1; i < timeSlotIds.Count; i++)
            {
                if (timeSlotIds[i] == timeSlotIds[i - 1] + 1)
                {
                    currentGroup.Add(timeSlotIds[i]);
                }
                else
                {
                    result.Add(currentGroup);
                    currentGroup = new List<int> { timeSlotIds[i] };
                }
            }

            result.Add(currentGroup);
            return result;
        }

        /// <summary>
        /// 获取节次范围字符串
        /// </summary>
        private string GetPeriodRange(List<int> timeSlotIds, List<TimeSlot> allTimeSlots)
        {
            if (timeSlotIds.Count == 1)
            {
                // 根据时间段的ID计算节次 (每12个时间段为一天)
                var timeSlot = allTimeSlots.First(ts => ts.TimeSlotId == timeSlotIds[0].ToString());
                int period = (timeSlotIds[0] % 12) + 1;
                return period.ToString();
            }
            else
            {
                var firstPeriod = (timeSlotIds[0] % 12) + 1;
                var lastPeriod = (timeSlotIds[timeSlotIds.Count - 1] % 12) + 1;
                return $"{firstPeriod}-{lastPeriod}";
            }
        }

        /// <summary>
        /// 计算总学时
        /// </summary>
        private int CalculateTotalHours(List<WeeklyScheduleItem> schedule)
        {
            int totalHours = 0;
            foreach (var item in schedule)
            {
                if (item.Period.Contains("-"))
                {
                    var periods = item.Period.Split('-');
                    if (periods.Length == 2 && int.TryParse(periods[1], out int end) && int.TryParse(periods[0], out int start))
                    {
                        totalHours += end - start + 1;
                    }
                }
                else
                {
                    totalHours += 1;
                }
            }
            return totalHours;
        }
    }

    /// <summary>
    /// 课程信息DTO
    /// </summary>
    public class CourseInfoDto
    {
        public string CourseId { get; set; }
        public string CourseName { get; set; }
        public string ClassId { get; set; }
        public string ClassName { get; set; }
        public string TeacherName { get; set; }
        public string ClassroomId { get; set; }
        public string RoomNumber { get; set; }
        public string BuildingName { get; set; }
        public string CampusName { get; set; }
        public string Semester { get; set; }
        public string Year { get; set; }
        public Class_Time WeekData { get; set; }
        public int StudentCount { get; set; }
        // 课程详细信息
        public string IsSelect { get; set; }
        public string IsExam { get; set; }
        public decimal Credits { get; set; }
        public string Information { get; set; }
        public int CourseBeginWeek { get; set; }
        public int CourseEndWeek { get; set; }
    }

    /// <summary>
    /// 课程详情DTO
    /// </summary>
    public class CourseDetailDto
    {
        public string CourseId { get; set; }
        public string CourseName { get; set; }
        public string CourseType { get; set; }
        public string AssessmentType { get; set; }
        public decimal Credits { get; set; }
        public string Information { get; set; }
    }
}