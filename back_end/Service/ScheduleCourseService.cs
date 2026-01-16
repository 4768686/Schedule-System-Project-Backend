// ScheduleCourseService.cs
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Model.Dto.ScheduleCourse;
using ScheduleCourseService.Interfaces;
using SqlSugar;
using Model.Entitys;
using System;

namespace ScheduleCourseService.Services
{
    public class ScheduleCourseService : IScheduleCourseService
    {
        private readonly ISqlSugarClient _db;

        public ScheduleCourseService(ISqlSugarClient db)
        {
            _db = db;
        }

        public async Task<List<ScheduleCourseDto>> GetAllCoursesAsync()
        {
            var query = _db.Queryable<Class>()
                .LeftJoin<Course>((c, course) => c.CourseId == course.CourseId)
                .LeftJoin<Teaches>((c, course, t) => c.ClassId == t.ClassId && c.CourseId == t.CourseId)
                .LeftJoin<Teacher>((c, course, t, teacher) => t.TeacherId == teacher.TeacherId)
                .Select((c, course, t, teacher) => new ScheduleCourseDto
                {
                    ClassId = c.ClassId,
                    CourseId = c.CourseId,
                    CourseName = course.Name,
                    TeacherName = teacher.TeacherName ?? "待分配",
                    Location = "待安排",
                    Year = c.Year,
                    Semester = c.Semester,
                    SelectedCount = SqlFunc.Subqueryable<Takes>()
                        .Where(takes => takes.CourseId == c.CourseId &&
                                       takes.ClassId == c.ClassId &&
                                       takes.Year.ToString() == c.Year &&
                                       takes.Semester.ToString() == c.Semester)
                        .Count(),
                    Capacity = c.Capacity
                });

            return await query.ToListAsync();
        }

        public async Task<List<ScheduleCourseDto>> ScheduleCoursesAsync(string year, string semester, List<string> constraints)
        {
            // 获取本学期所有课程
            var classes = await _db.Queryable<Class>()
                .Where(c => c.Year == year && c.Semester == semester)
                .ToListAsync();

            // 获取所有教室信息
            var classrooms = await _db.Queryable<Classroom>()
                .ToListAsync();

            // 获取所有教师信息
            var teachers = await _db.Queryable<Teacher>()
                .ToListAsync();

            // 获取所有课程信息
            var courses = await _db.Queryable<Course>()
                .ToListAsync();

            // 获取所有授课关系
            var teaches = await _db.Queryable<Teaches>()
                .Where(t => t.Year == year && t.Semester == semester)
                .ToListAsync();

            // 获取所有选课关系
            var takes = await _db.Queryable<Takes>()
                .Where(t => t.Year.ToString() == year && t.Semester.ToString() == semester)
                .ToListAsync();

            // 初始化排课结果
            var result = new List<ScheduleCourseDto>();

            // 创建时间槽占用表 (7天×12节课=84个时间槽)
            var timeSlotOccupancy = new bool[7, 12];

            // 创建教室占用表
            var classroomOccupancy = new Dictionary<string, bool[,]>();
            foreach (var classroom in classrooms)
            {
                classroomOccupancy[classroom.ClassroomId] = new bool[7, 12];
            }

            // 创建教师占用表
            var teacherOccupancy = new Dictionary<string, bool[,]>();
            foreach (var teacher in teachers)
            {
                teacherOccupancy[teacher.TeacherId] = new bool[7, 12];
            }

            // 按课程人数降序排序，优先安排人数多的课程
            var classList = classes.OrderByDescending(c =>
                takes.Count(t => t.CourseId == c.CourseId && t.ClassId == c.ClassId)).ToList();

            // 检查是否启用"同一课程连续安排"约束
            bool requireConsecutiveClasses = constraints.Contains("consecutiveClasses");

            // 检查是否允许周六周日排课
            bool allowSaturday = constraints.Contains("allowSaturday");
            bool allowSunday = constraints.Contains("allowSunday");

            // 创建课程已安排天数记录表
            var courseScheduledDays = new Dictionary<string, HashSet<int>>();

            foreach (var classItem in classList)
            {
                var course = courses.FirstOrDefault(c => c.CourseId == classItem.CourseId);
                if (course == null) continue;

                var classTeachers = teaches.Where(t =>
                    t.CourseId == classItem.CourseId && t.ClassId == classItem.ClassId).ToList();

                // 获取选课人数
                var selectedCount = takes.Count(t =>
                    t.CourseId == classItem.CourseId && t.ClassId == classItem.ClassId);

                // 计算每周上课次数
                int? timesPerWeek = course.TimesPerWeek / 2; // TimesPerWeek是总节数，除以2得到每周上课次数

                // 初始化课程已安排天数记录
                string courseKey = $"{classItem.CourseId}-{classItem.ClassId}";
                if (!courseScheduledDays.ContainsKey(courseKey))
                {
                    courseScheduledDays[courseKey] = new HashSet<int>();
                }

                // 寻找合适的教室
                var suitableClassrooms = classrooms
                    .Where(c => c.Capacity >= selectedCount)
                    .OrderBy(c => c.Capacity) // 优先选择容量接近的教室
                    .ToList();

                if (!suitableClassrooms.Any())
                {
                    // 没有合适教室，跳过此课程
                    result.Add(new ScheduleCourseDto
                    {
                        ClassId = classItem.ClassId,
                        CourseId = classItem.CourseId,
                        CourseName = course.Name,
                        TeacherName = string.Join(",", classTeachers.Select(t =>
                            teachers.FirstOrDefault(teacher => teacher.TeacherId == t.TeacherId)?.TeacherName)),
                        Location = "无合适教室",
                        Year = classItem.Year,
                        Semester = classItem.Semester,
                        SelectedCount = selectedCount,
                        Capacity = classItem.Capacity,
                        TimeSlots = new List<string>() // 空时间槽
                    });
                    continue;
                }

                // 寻找合适的时间段
                var timeSlots = new List<string>();
                var assignedClassroom = "";
                var success = false;

                // 尝试不同的时间段组合
                for (int attempt = 0; attempt < 50 && !success; attempt++)
                {
                    timeSlots.Clear();
                    assignedClassroom = "";

                    // 重置已安排天数记录（每次尝试都重新开始）
                    courseScheduledDays[courseKey] = new HashSet<int>();

                    // 尝试每个合适的教室
                    foreach (var classroom in suitableClassrooms)
                    {
                        // 尝试不同的时间段
                        for (int day = 0; day < 7 && timeSlots.Count < timesPerWeek; day++)
                        {
                            // 检查周六周日约束
                            if (day == 5 && !allowSaturday) continue; // 周六不允许排课
                            if (day == 6 && !allowSunday) continue;   // 周日不允许排课

                            // 如果未启用"同一课程连续安排"约束，且该课程已在该天安排过，则跳过
                            if (!requireConsecutiveClasses && courseScheduledDays[courseKey].Contains(day))
                            {
                                continue;
                            }

                            // 根据约束条件调整可用时间段
                            var availableSlots = GetAvailableSlots(day, constraints);

                            foreach (var slot in availableSlots)
                            {
                                if (timeSlots.Count >= timesPerWeek) break;

                                var timeKey = $"{day}-{slot}";
                                var nextSlot = slot + 1;
                                var nextTimeKey = $"{day}-{nextSlot}";

                                // 检查教室是否可用
                                bool classroomAvailable = !classroomOccupancy[classroom.ClassroomId][day, slot] &&
                                                         !classroomOccupancy[classroom.ClassroomId][day, nextSlot];

                                // 检查教师是否可用
                                bool teachersAvailable = true;
                                foreach (var teacher in classTeachers)
                                {
                                    if (teacherOccupancy[teacher.TeacherId][day, slot] ||
                                        teacherOccupancy[teacher.TeacherId][day, nextSlot])
                                    {
                                        teachersAvailable = false;
                                        break;
                                    }
                                }

                                if (classroomAvailable && teachersAvailable)
                                {
                                    // 占用教室和时间
                                    classroomOccupancy[classroom.ClassroomId][day, slot] = true;
                                    classroomOccupancy[classroom.ClassroomId][day, nextSlot] = true;

                                    foreach (var teacher in classTeachers)
                                    {
                                        teacherOccupancy[teacher.TeacherId][day, slot] = true;
                                        teacherOccupancy[teacher.TeacherId][day, nextSlot] = true;
                                    }

                                    // 记录时间槽
                                    int timeSlotId1 = day * 12 + slot;
                                    int timeSlotId2 = day * 12 + nextSlot;
                                    timeSlots.Add($"{timeSlotId1},{timeSlotId2}");

                                    assignedClassroom = classroom.ClassroomId;

                                    // 记录该课程已安排的天数
                                    courseScheduledDays[courseKey].Add(day);

                                    // 如果未启用"同一课程连续安排"约束，则跳过该天剩余的时间段
                                    if (!requireConsecutiveClasses)
                                    {
                                        break;
                                    }
                                }
                            }
                        }

                        if (timeSlots.Count >= timesPerWeek)
                        {
                            success = true;
                            break;
                        }
                    }
                }

                // 创建课程DTO
                var courseDto = new ScheduleCourseDto
                {
                    ClassId = classItem.ClassId,
                    CourseId = classItem.CourseId,
                    CourseName = course.Name,
                    TeacherName = string.Join(",", classTeachers.Select(t =>
                        teachers.FirstOrDefault(teacher => teacher.TeacherId == t.TeacherId)?.TeacherName)),
                    Location = success ? assignedClassroom : "未安排",
                    Year = classItem.Year,
                    Semester = classItem.Semester,
                    SelectedCount = selectedCount,
                    Capacity = classItem.Capacity,
                    TimeSlots = timeSlots // 设置时间槽
                };

                // 添加时间槽信息
                if (success && timeSlots.Any())
                {
                    // 保存到数据库
                    await SaveScheduleToDatabase(classItem, assignedClassroom, timeSlots, course.CourseBeginWeek, course.CourseEndWeek);
                }

                result.Add(courseDto);
            }

            return result;
        }

        private List<int> GetAvailableSlots(int day, List<string> constraints)
        {
            var availableSlots = new List<int>();

            // 默认可用时间段: 0,2,4,6,8,10 (对应1-2,3-4,5-6,7-8,9-10,11-12节)
            var defaultSlots = new[] { 0, 2, 4, 6, 8, 10 };

            // 应用约束条件
            foreach (var slot in defaultSlots)
            {
                bool valid = true;

                // 晚上尽可能少排课 (晚上指17:00以后，对应第9节及以后)
                if (constraints.Contains("avoidEvening") && slot >= 8)
                {
                    valid = false;
                }

                // 周二下午不排课
                if (constraints.Contains("tuesdayAfternoonOff") && day == 1 && slot >= 4)
                {
                    valid = false;
                }

                // 避免午餐时间排课 (第5-6节，11:30-13:00)
                if (constraints.Contains("avoidLunchBreak") && (slot == 4 || slot == 5))
                {
                    valid = false;
                }

                if (valid)
                {
                    availableSlots.Add(slot);
                }
            }

            return availableSlots;
        }

        private async Task SaveScheduleToDatabase(Class classItem, string classroomId, List<string> timeSlots, int startWeek, int endWeek)
        {
            // 保存到CLASS_CLASSROOM表
            var classClassroom = new Class_Classroom
            {
                CourseId = classItem.CourseId,
                ClassId = classItem.ClassId,
                Semester = classItem.Semester,
                Year = classItem.Year,
                ClassroomId = classroomId
            };

            await _db.Insertable(classClassroom).ExecuteCommandAsync();

            // 保存到CLASS_TIME表
            var classTime = new Class_Time
            {
                CourseId = classItem.CourseId,
                ClassId = classItem.ClassId,
                Semester = classItem.Semester,
                Year = classItem.Year
            };

            // 初始化所有周次为空
            for (int i = 1; i <= 22; i++)
            {
                var weekProperty = typeof(Class_Time).GetProperty($"Week{i}");
                if (weekProperty != null)
                {
                    weekProperty.SetValue(classTime, "");
                }
            }

            // 设置上课周次的时间槽
            for (int week = startWeek; week <= endWeek; week++)
            {
                if (week >= 1 && week <= 22)
                {
                    var weekProperty = typeof(Class_Time).GetProperty($"Week{week}");
                    if (weekProperty != null)
                    {
                        // 将所有时间槽合并为一个字符串，用逗号分隔
                        weekProperty.SetValue(classTime, string.Join(",", timeSlots));
                    }
                }
            }

            await _db.Insertable(classTime).ExecuteCommandAsync();
        }
    }
}