using System;
using Interface;
using Model.Dto.MyTeaching;
using Model.Entitys;
using Model.Other;
using SqlSugar;
using Model.Dto.Relation;

namespace Service
{
    public class MyTeachingService : IMyTeachingService
    {
        private readonly ISqlSugarClient _db;

        public MyTeachingService(ISqlSugarClient db)
        {
            _db = db;
        }

        /// <summary>
        /// 获取我的授课信息
        /// </summary>
        public async Task<ApiResult> GetMyTeachingAsync(MyTeachingSearchParams searchParams)
        {
            try
            {
                Console.WriteLine("=== MyTeachingService.GetMyTeachingAsync 开始 ===");
                Console.WriteLine($"搜索参数: TeacherId={searchParams.TeacherId}, Year={searchParams.Year}, Semester={searchParams.Semester}");

                // 查询教师的授课信息 - 先简化查询，不使用ClassClassroom表
                var query = _db.Queryable<Teaches>()
                    .LeftJoin<Course>((t, c) => t.CourseId == c.CourseId)
                    .LeftJoin<Class>((t, c, cl) => t.ClassId == cl.ClassId)
                    .Where((t, c, cl) => t.TeacherId == searchParams.TeacherId)
                    .Where((t, c, cl) => t.Year.ToString() == searchParams.Year)
                    .Where((t, c, cl) => t.Semester.ToString() == searchParams.Semester);

                // 添加额外的筛选条件
                if (!string.IsNullOrEmpty(searchParams.CourseId))
                {
                    query = query.Where((t, c, cl) => t.CourseId == searchParams.CourseId);
                }

                if (!string.IsNullOrEmpty(searchParams.ClassName))
                {
                    query = query.Where((t, c, cl) => cl.Name.Contains(searchParams.ClassName));
                }

                // 应用排序
                query = query.OrderBy((t, c, cl) => cl.Name)
                    .OrderBy((t, c, cl) => c.Name);

                // 执行查询并投影
                var result = await query.Select((t, c, cl) => new MyTeachingRes
                {
                    courseId = t.CourseId,
                    courseName = c.Name ?? "",
                    className = cl.Name ?? "",
                    classroom = "", // 暂时设为空，因为不再连接Classroom表
                    dayOfWeek = 1, // 暂时设为1，后续可以根据实际需求调整
                    startTime = "08:00", // 暂时设为默认值，后续可以根据实际需求调整
                    endTime = "09:40", // 暂时设为默认值，后续可以根据实际需求调整
                    year = t.Year.ToString(),
                    semester = t.Semester.ToString(),
                    week = 1 // 默认第一周，可以根据需要调整
                }).ToListAsync();

                Console.WriteLine($"查询结果数量: {result.Count}");

                Console.WriteLine("=== 获取我的授课信息完成 ===");
                return ResultHelper.Success(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"获取我的授课信息异常: {ex.Message}");
                Console.WriteLine($"异常堆栈: {ex.StackTrace}");
                return ResultHelper.Error($"获取授课信息失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 获取我的授课课程班级列表
        /// </summary>
        public async Task<ApiResult> GetMyTeachingClassesAsync(MyTeachingSearchParams searchParams)
        {
            try
            {
                // 查询教师所教的课程和班级信息
                var query = _db.Queryable<Teaches>()
                    .InnerJoin<Course>((t, c) => t.CourseId == c.CourseId)
                    .InnerJoin<Class>((t, c, cl) => t.ClassId == cl.ClassId)
                    .LeftJoin<ClassTime>((t, c, cl, ct) => t.CourseId == ct.CourseId && t.ClassId == ct.ClassId && t.Year == ct.Year && t.Semester == ct.Semester)
                    .Where((t, c, cl, ct) => t.TeacherId.Trim() == searchParams.TeacherId.Trim())
                    .Where((t, c, cl, ct) => t.Year == searchParams.Year)
                    .Where((t, c, cl, ct) => t.Semester == searchParams.Semester);

                // 添加额外的筛选条件
                if (!string.IsNullOrEmpty(searchParams.CourseId))
                {
                    query = query.Where((t, c, cl, ct) => t.CourseId == searchParams.CourseId);
                }

                if (!string.IsNullOrEmpty(searchParams.ClassName))
                {
                    query = query.Where((t, c, cl, ct) => cl.Name.Contains(searchParams.ClassName));
                }

                // 应用排序
                query = query.OrderBy((t, c, cl, ct) => c.Name)
                    .OrderBy((t, c, cl, ct) => cl.Name);

                // 执行查询并投影，返回课程班级信息
                var tempResult = await query.Select((t, c, cl, ct) => new
                {
                    CourseId = t.CourseId,
                    CourseName = c.Name ?? "",
                    ClassId = t.ClassId,
                    ClassName = cl.Name ?? "",
                    Year = t.Year,
                    Semester = t.Semester,
                    CourseType = c.IsSelect == "Y" ? "选修" : "必修",
                    AssessmentType = c.IsExam == "Y" ? "考试" : "考查",
                    Credits = c.Credits,
                    StartWeek = c.CourseBeginWeek,
                    EndWeek = c.CourseEndWeek
                }).ToListAsync();

                // 去重处理，按课程ID和班级ID分组
                var result = tempResult
                    .GroupBy(temp => new { temp.CourseId, temp.ClassId })
                    .Select(group => group.First())
                    .Select(temp => new MyTeachingRes
                    {
                        courseId = temp.CourseId,
                        courseName = temp.CourseName,
                        className = temp.ClassName,
                        classroom = "",
                        dayOfWeek = 0,
                        startTime = "",
                        endTime = "",
                        year = temp.Year.ToString(),
                        semester = temp.Semester == "1" ? "第一学期" : "第二学期",
                        week = 0,
                        period = 0,
                        studentId = "",
                        studentName = "",
                        studentSex = "",
                        studentGPA = 0,
                        studentCredits = 0,
                        courseType = temp.CourseType,
                        assessmentType = temp.AssessmentType,
                        credits = temp.Credits,
                        startWeek = temp.StartWeek,
                        endWeek = temp.EndWeek
                    }).ToList();

                return ResultHelper.Success(result);
            }
            catch (Exception ex)
            {
                return ResultHelper.Error($"获取课程班级列表失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 获取指定班级的学生信息
        /// </summary>
        public async Task<ApiResult> GetClassStudentsAsync(MyTeachingSearchParams searchParams)
        {
            try
            {
                // 查询指定班级的学生信息
                var query = _db.Queryable<Teaches>()
                    .LeftJoin<Course>((t, c) => t.CourseId == c.CourseId)
                    .LeftJoin<Class>((t, c, cl) => t.ClassId == cl.ClassId)
                    .InnerJoin<Takes>((t, c, cl, tk) => t.CourseId == tk.CourseId && t.ClassId == tk.ClassId && int.Parse(t.Year) == tk.Year && int.Parse(t.Semester) == tk.Semester)
                    .InnerJoin<Student>((t, c, cl, tk, s) => tk.StudentId == s.Id)
                    .LeftJoin<Major>((t, c, cl, tk, s, m) => s.MajorId == m.MajorId)
                    .Where((t, c, cl, tk, s, m) => t.TeacherId.Trim() == searchParams.TeacherId.Trim())
                    .Where((t, c, cl, tk, s, m) => t.Year == searchParams.Year)
                    .Where((t, c, cl, tk, s, m) => t.Semester == searchParams.Semester)
                    .Where((t, c, cl, tk, s, m) => t.CourseId == searchParams.CourseId)
                    .Where((t, c, cl, tk, s, m) => cl.Name == searchParams.ClassName)
                    .Where((t, c, cl, tk, s, m) => !string.IsNullOrEmpty(tk.StudentId)); // 确保学生ID不为空

                // 执行查询并投影，返回学生信息
                var tempResult = await query.Select((t, c, cl, tk, s, m) => new
                {
                    CourseId = t.CourseId,
                    CourseName = c.Name ?? "",
                    ClassId = t.ClassId,
                    ClassName = cl.Name ?? "",
                    StudentId = tk.StudentId,
                    StudentName = s.Name ?? "",
                    StudentSex = s.Sex ?? "",
                    MajorId = s.MajorId ?? "",
                    MajorName = m.Name ?? "",
                    StartYear = s.StartYear ?? 0,
                    Year = t.Year,
                    Semester = t.Semester
                }).ToListAsync();

                // 去重处理，按学生ID分组
                var result = tempResult
                    .GroupBy(temp => temp.StudentId)
                    .Select(group => group.First())
                    .Select(temp => new MyTeachingRes
                    {
                        courseId = temp.CourseId,
                        courseName = temp.CourseName,
                        className = temp.ClassName,
                        classroom = "",
                        dayOfWeek = 0,
                        startTime = "",
                        endTime = "",
                        year = temp.Year.ToString(),
                        semester = temp.Semester == "1" ? "第一学期" : "第二学期",
                        week = 0,
                        period = 0,
                        studentId = temp.StudentId,
                        studentName = temp.StudentName,
                        studentSex = temp.StudentSex,
                        studentGPA = 0,
                        studentCredits = 0,
                        studentMajorId = temp.MajorId,
                        studentMajorName = temp.MajorName,
                        studentStartYear = temp.StartYear
                    }).ToList();

                return ResultHelper.Success(result);
            }
            catch (Exception ex)
            {
                return ResultHelper.Error($"获取班级学生信息失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 根据节次计算上课时间
        /// </summary>
        private string GetTimeFromPeriod(int period, bool isEndTime = false)
        {
            switch (period)
            {
                case 1:
                    return isEndTime ? "09:40" : "08:00";
                case 2:
                    return isEndTime ? "11:40" : "10:00";
                case 3:
                    return isEndTime ? "14:40" : "13:00";
                case 4:
                    return isEndTime ? "16:40" : "15:00";
                case 5:
                    return isEndTime ? "18:40" : "17:00";
                case 6:
                    return isEndTime ? "20:40" : "19:00";
                default:
                    return isEndTime ? "09:40" : "08:00";
            }
        }
    }
}
