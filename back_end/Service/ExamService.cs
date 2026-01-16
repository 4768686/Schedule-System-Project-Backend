using Interface;
using Model.Dto.Exam;
using Model.Entitys;
using Model.Other;
using SqlSugar;
using System.Linq;

namespace Service
{
    public class ExamService : IExamService
    {
        private readonly ISqlSugarClient _db;

        public ExamService(ISqlSugarClient db)
        {
            _db = db;
        }

        /// <summary>
        /// 获取考试安排列表
        /// </summary>
        public async Task<ApiResult> GetExamScheduleListAsync(ExamScheduleSearchParams searchParams)
        {
            try
            {
                Console.WriteLine("=== 开始查询考试安排列表 ===");
                Console.WriteLine($"搜索参数: ExamId={searchParams.ExamId}, CourseId={searchParams.CourseId}, TimeSlotId={searchParams.TimeSlotId}, ClassroomId={searchParams.ClassroomId}, Semester={searchParams.Semester}, Year={searchParams.Year}");

                // 调试：先测试时间段表是否有数据
                var timeSlotCount = await _db.Queryable<TimeSlot>().CountAsync();
                Console.WriteLine($"TIME_SLOT表中共有 {timeSlotCount} 条记录");
                
                if (timeSlotCount > 0)
                {
                    var sampleTimeSlots = await _db.Queryable<TimeSlot>().Take(3).ToListAsync();
                    foreach (var ts in sampleTimeSlots)
                    {
                        Console.WriteLine($"时间段ID: {ts.TimeSlotId}, 开始时间: {ts.StartTime}, 结束时间: {ts.EndTime}");
                    }
                }
                
                // 调试：检查EXAMS表中的时间段ID
                var examCount = await _db.Queryable<Exams>().CountAsync();
                Console.WriteLine($"EXAMS表中共有 {examCount} 条记录");
                
                if (examCount > 0)
                {
                    var sampleExams = await _db.Queryable<Exams>().Take(3).ToListAsync();
                    foreach (var exam in sampleExams)
                    {
                        Console.WriteLine($"考试ID: {exam.ExamId}, 时间段ID: {exam.TimeSlotId}");
                    }
                }

                // 使用 SqlSugar 的 Queryable 方法，关联 TIME_SLOT 表和 COURSE 表
                var query = _db.Queryable<Exams>()
                    .LeftJoin<TimeSlot>((e, ts) => e.TimeSlotId == ts.TimeSlotId)
                    .LeftJoin<Course>((e, ts, c) => e.CourseId == c.CourseId);

                // 构建查询条件
                if (!string.IsNullOrEmpty(searchParams.ExamId))
                {
                    query = query.Where((e, ts, c) => e.ExamId == searchParams.ExamId);
                }

                if (!string.IsNullOrEmpty(searchParams.CourseId))
                {
                    query = query.Where((e, ts, c) => e.CourseId.Contains(searchParams.CourseId));
                }

                if (!string.IsNullOrEmpty(searchParams.TimeSlotId))
                {
                    query = query.Where((e, ts, c) => e.TimeSlotId.Contains(searchParams.TimeSlotId));
                }

                if (!string.IsNullOrEmpty(searchParams.ClassroomId))
                {
                    query = query.Where((e, ts, c) => e.ClassroomId.Contains(searchParams.ClassroomId));
                }

                if (searchParams.Semester.HasValue)
                {
                    query = query.Where((e, ts, c) => e.Semester == searchParams.Semester.Value);
                }

                if (searchParams.Year.HasValue)
                {
                    query = query.Where((e, ts, c) => e.Year == searchParams.Year.Value);
                }

                var examsWithTimeSlots = await query.Select((e, ts, c) => new
                {
                    ExamId = e.ExamId,
                    CourseId = e.CourseId,
                    CourseName = c.Name ?? "",
                    TimeSlotId = e.TimeSlotId,
                    ClassroomId = e.ClassroomId,
                    Semester = e.Semester,
                    Year = e.Year,
                    TimeSlotStartTime = ts.StartTime,
                    TimeSlotEndTime = ts.EndTime
                }).ToListAsync();
                
                Console.WriteLine($"查询到 {examsWithTimeSlots.Count} 条记录");
                
                // 调试：检查时间段信息
                foreach (var item in examsWithTimeSlots.Take(3))
                {
                    Console.WriteLine($"考试ID: {item.ExamId}, 时间段ID: {item.TimeSlotId}, 开始时间: {item.TimeSlotStartTime}, 结束时间: {item.TimeSlotEndTime}");
                }
                
                // 在内存中进行排序
                var sortedExams = examsWithTimeSlots.OrderBy(x => x.Year)
                            .ThenBy(x => x.Semester)
                            .ThenBy(x => x.ExamId)
                            .ToList();

                // 转换为 DTO
                var result = sortedExams.Select(x => new ExamScheduleItem
                {
                    examId = x.ExamId ?? "",
                    courseId = x.CourseId ?? "",
                    courseName = x.CourseName ?? "",
                    timeSlotId = x.TimeSlotId ?? "",
                    timeSlotDisplay = x.TimeSlotStartTime != default(DateTime) && x.TimeSlotEndTime != default(DateTime) ? 
                        $"{x.TimeSlotStartTime:yyyy-MM-dd HH:mm} - {x.TimeSlotEndTime:HH:mm}" : 
                        x.TimeSlotId ?? "",
                    classroomId = x.ClassroomId ?? "",
                    semester = x.Semester,
                    year = x.Year,
                    semesterDisplay = x.Semester == 0 ? "春季学期" : "秋季学期"
                }).ToList();

                Console.WriteLine("=== 查询考试安排列表完成 ===");
                return ResultHelper.Success(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"查询考试安排列表异常: {ex.Message}");
                return ResultHelper.Error($"获取考试安排列表失败: {ex.Message}");
            }
        }
    }
}