using Interface;
using Model.Dto.GradeQuery;
using Model.Entitys;
using SqlSugar;

namespace Service
{
    public class GradeQueryService : IGradeQueryService
    {
        private readonly ISqlSugarClient _db;

        public GradeQueryService(ISqlSugarClient db)
        {
            _db = db;
        }

        public async Task<List<GradeQueryRes>> GetGradesByStudentAsync(string studentId)
        {
            try
            {
                Console.WriteLine($"开始查询学生 {studentId} 的成绩信息");
                
                // 先查询Takes表获取基本成绩信息
                var takesList = await _db.Queryable<Takes>()
                    .Where(t => t.StudentId == studentId)
                    .ToListAsync();

                Console.WriteLine($"查询到 {takesList.Count} 条选课记录");

                if (!takesList.Any())
                    return new List<GradeQueryRes>();

                var result = new List<GradeQueryRes>();

                foreach (var take in takesList)
                {
                    Console.WriteLine($"处理选课记录: 学生ID={take.StudentId}, 课程ID={take.CourseId}, 班级ID={take.ClassId}, 学期={take.Semester}, 学年={take.Year}");
                    
                    // 查询班级信息
                    var classInfo = await _db.Queryable<Class>()
                        .Where(c => c.ClassId == take.ClassId && c.CourseId == take.CourseId)
                        .FirstAsync();

                    // 查询课程信息 - 使用匿名对象避免字段映射问题
                    var courseInfo = await _db.Ado.SqlQueryAsync<dynamic>(
                        "SELECT COURSE_ID, NAME, CREDITS FROM COURSE WHERE COURSE_ID = :courseId",
                        new { courseId = take.CourseId }
                    ).ConfigureAwait(false);
                    
                    var course = courseInfo.FirstOrDefault();
                    
                    // 安全地访问动态对象属性
                    string courseName = "";
                    int courseCredits = 0;
                    if (course != null)
                    {
                        courseName = ((IDictionary<string, object>)course).ContainsKey("NAME") 
                            ? ((IDictionary<string, object>)course)["NAME"]?.ToString() ?? "" 
                            : "";
                        courseCredits = ((IDictionary<string, object>)course).ContainsKey("CREDITS") 
                            ? Convert.ToInt32(((IDictionary<string, object>)course)["CREDITS"] ?? 0) 
                            : 0;
                    }

                    // 查询用户信息
                    var userInfo = await _db.Queryable<Users>()
                        .Where(u => u.Id == take.StudentId)
                        .FirstAsync();

                    Console.WriteLine($"查询结果: 班级={classInfo?.Name ?? "null"}, 课程={courseName}, 用户={userInfo?.Name ?? "null"}");

                    if (classInfo != null && courseName != "" && userInfo != null)
                    {
                        var gradeRes = new GradeQueryRes
                        {
                            StudentId = take.StudentId,
                            StudentName = userInfo.Name ?? "",
                            CourseId = take.CourseId,
                            CourseName = courseName,
                            ClassId = take.ClassId,
                            ClassName = classInfo.Name ?? "",
                            Grade = take.Grade ?? "",
                            Credits = courseCredits,
                            Year = take.Year.ToString(),
                            Semester = take.Semester.ToString(),
                            State = take.State.ToString() ?? ""
                        };
                        
                        result.Add(gradeRes);
                        Console.WriteLine($"添加成绩记录: {gradeRes.CourseName} - {gradeRes.Grade}");
                    }
                }

                // 按学年和学期排序
                var finalResult = result.OrderBy(g => g.Year).ThenBy(g => g.Semester).ToList();
                Console.WriteLine($"最终返回 {finalResult.Count} 条成绩记录");
                return finalResult;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"查询成绩失败: {ex.Message}");
                throw new Exception($"查询成绩失败: {ex.Message}");
            }
        }

        public async Task<List<GradeQueryRes>> GetGradesByConditionAsync(GradeQueryReq req)
        {
            try
            {
                // 先查询Takes表获取基本成绩信息
                var takesQuery = _db.Queryable<Takes>();

                // 添加查询条件
                if (!string.IsNullOrEmpty(req.StudentId))
                    takesQuery = takesQuery.Where(t => t.StudentId.Contains(req.StudentId));
                
                if (!string.IsNullOrEmpty(req.Grade))
                    takesQuery = takesQuery.Where(t => t.Grade == req.Grade);

                var takesList = await takesQuery.ToListAsync();

                if (!takesList.Any())
                    return new List<GradeQueryRes>();

                var result = new List<GradeQueryRes>();

                foreach (var take in takesList)
                {
                    // 查询班级信息
                    var classInfo = await _db.Queryable<Class>()
                        .Where(c => c.ClassId == take.ClassId && c.CourseId == take.CourseId)
                        .FirstAsync();

                    // 查询课程信息 - 使用匿名对象避免字段映射问题
                    var courseInfo = await _db.Ado.SqlQueryAsync<dynamic>(
                        "SELECT COURSE_ID, NAME, CREDITS FROM COURSE WHERE COURSE_ID = :courseId",
                        new { courseId = take.CourseId }
                    ).ConfigureAwait(false);
                    
                    var course = courseInfo.FirstOrDefault();
                    
                    // 安全地访问动态对象属性
                    string courseName = "";
                    int courseCredits = 0;
                    if (course != null)
                    {
                        courseName = ((IDictionary<string, object>)course).ContainsKey("NAME") 
                            ? ((IDictionary<string, object>)course)["NAME"]?.ToString() ?? "" 
                            : "";
                        courseCredits = ((IDictionary<string, object>)course).ContainsKey("CREDITS") 
                            ? Convert.ToInt32(((IDictionary<string, object>)course)["CREDITS"] ?? 0) 
                            : 0;
                    }

                    // 查询用户信息
                    var userInfo = await _db.Queryable<Users>()
                        .Where(u => u.Id == take.StudentId)
                        .FirstAsync();

                    // 应用额外的查询条件
                    if (req.Year.HasValue && take.Year.ToString() != req.Year.ToString())
                        continue;
                    
                    if (!string.IsNullOrEmpty(req.Semester) && take.Semester.ToString() != req.Semester)
                        continue;
                    
                    if (!string.IsNullOrEmpty(req.StudentName) && !(userInfo?.Name?.Contains(req.StudentName) ?? false))
                        continue;
                    
                    if (!string.IsNullOrEmpty(req.CourseName) && !(courseName?.Contains(req.CourseName) ?? false))
                        continue;

                    if (classInfo != null && courseName != "" && userInfo != null)
                    {
                        result.Add(new GradeQueryRes
                        {
                            StudentId = take.StudentId,
                            StudentName = userInfo.Name ?? "",
                            CourseId = take.CourseId,
                            CourseName = courseName,
                            ClassId = take.ClassId,
                            ClassName = classInfo.Name ?? "",
                            Grade = take.Grade ?? "",
                            Credits = courseCredits,
                            Year = take.Year.ToString(),
                            Semester = take.Semester.ToString(),
                            State = take.State.ToString() ?? ""
                        });
                    }
                }

                // 按学年和学期排序
                var finalResult2 = result.OrderBy(g => g.Year).ThenBy(g => g.Semester).ToList();
                Console.WriteLine($"条件查询最终返回 {finalResult2.Count} 条成绩记录");
                return finalResult2;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"条件查询成绩失败: {ex.Message}");
                throw new Exception($"查询成绩失败: {ex.Message}");
            }
        }

        public async Task<GradeSummaryRes> GetGradeSummaryAsync(string studentId)
        {
            try
            {
                Console.WriteLine($"开始获取学生 {studentId} 的成绩汇总");
                var grades = await GetGradesByStudentAsync(studentId);
                Console.WriteLine($"获取到 {grades?.Count ?? 0} 条成绩记录");
                
                if (grades == null || !grades.Any())
                    throw new Exception("未找到学生成绩信息");

                var student = grades.FirstOrDefault();
                if (student == null)
                    throw new Exception("未找到学生信息");

                var totalCredits = grades.Sum(g => g.Credits);
                var passedCredits = grades.Count(g => !string.IsNullOrEmpty(g.Grade) && (g.Grade == "优" || g.Grade == "良" || g.Grade == "中" || g.Grade == "及格"));
                var passRate = grades.Any() ? (double)passedCredits / grades.Count * 100 : 0;
                
                // 添加详细的调试信息
                Console.WriteLine("=== 成绩详情调试信息 ===");
                foreach (var grade in grades)
                {
                    Console.WriteLine($"课程: {grade.CourseName}, 成绩: '{grade.Grade}', 学分: {grade.Credits}, 是否通过: {!string.IsNullOrEmpty(grade.Grade) && (grade.Grade == "优" || grade.Grade == "良" || grade.Grade == "中" || grade.Grade == "及格")}");
                }
                Console.WriteLine($"总课程数: {grades.Count}");
                Console.WriteLine($"总学分: {totalCredits}");
                Console.WriteLine($"通过学分: {passedCredits}");
                Console.WriteLine($"通过率: {passRate:F2}%");
                Console.WriteLine("=== 调试信息结束 ===");
                
                // 计算平均绩点
                var totalGpa = 0.0;
                var validGradeCount = 0;
                foreach (var grade in grades)
                {
                    if (!string.IsNullOrEmpty(grade.Grade))
                    {
                        var gpa = GetGpaByGrade(grade.Grade);
                        totalGpa += gpa * grade.Credits;
                        validGradeCount += grade.Credits;
                    }
                }
                var averageGpa = validGradeCount > 0 ? totalGpa / validGradeCount : 0.0;
                
                Console.WriteLine($"计算汇总: 总学分={totalCredits}, 通过学分={passedCredits}, 通过率={passRate:F2}%, 平均绩点={averageGpa:F2}");
                
                var summary = new GradeSummaryRes
                {
                    StudentId = student.StudentId,
                    StudentName = student.StudentName,
                    Grades = grades,
                    TotalCredits = totalCredits,
                    PassedCredits = passedCredits,
                    PassRate = passRate,
                    AverageGpa = averageGpa
                };

                Console.WriteLine($"成绩汇总完成: 学生={summary.StudentName}, 记录数={summary.Grades.Count}");
                return summary;
            }
            catch (Exception ex)
            {
                throw new Exception($"获取成绩汇总失败: {ex.Message}");
            }
        }

        public async Task<Dictionary<string, List<GradeQueryRes>>> GetGradesBySemesterAsync(string studentId)
        {
            try
            {
                Console.WriteLine($"开始获取学生 {studentId} 的学期分组成绩");
                var grades = await GetGradesByStudentAsync(studentId);
                Console.WriteLine($"获取到 {grades?.Count ?? 0} 条成绩记录");
                
                if (grades == null || !grades.Any())
                    return new Dictionary<string, List<GradeQueryRes>>();

                // 按学年学期分组，将学期0/1转换为中文
                var groupedGrades = grades
                    .GroupBy(g => $"{g.Year}-{(g.Semester == "0" ? "第一学期" : "第二学期")}")
                    .ToDictionary(
                        group => group.Key,
                        group => group.ToList()
                    );

                Console.WriteLine($"按学期分组完成，共 {groupedGrades.Count} 个学期");
                foreach (var group in groupedGrades)
                {
                    Console.WriteLine($"学期 {group.Key}: {group.Value.Count} 门课程");
                }

                return groupedGrades;
            }
            catch (Exception ex)
            {
                throw new Exception($"获取按学期分组的成绩失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 根据成绩等级获取GPA值
        /// </summary>
        private double GetGpaByGrade(string grade)
        {
            return grade switch
            {
                "优" => 5.0,
                "良" => 4.0,
                "中" => 3.0,
                "及格" => 2.0,
                "不及格" => 0.0,
                _ => 0.0
            };
        }
    }
}
