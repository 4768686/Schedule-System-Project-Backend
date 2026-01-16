using Microsoft.AspNetCore.Mvc;
using Interface;
using Model.Dto.Exam;
using Model.Other;
using WebAPI.Controllers;
using SqlSugar;
using Model.Entitys;

namespace ScheduleSystemProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExamController : BaseController
    {
        private readonly IExamService _examService;
        private readonly ISqlSugarClient _db;

        public ExamController(IExamService examService, ISqlSugarClient db)
        {
            _examService = examService;
            _db = db;
        }

        /// <summary>
        /// 获取考试安排列表
        /// </summary>
        /// <param name="examId">考试ID</param>
        /// <param name="courseId">课程ID</param>
        /// <param name="timeSlotId">时间段ID</param>
        /// <param name="classroomId">教室ID</param>
        /// <param name="semester">学期</param>
        /// <param name="year">学年</param>
        /// <returns>考试安排列表</returns>
        [HttpGet("schedule")]
        public async Task<ApiResult> GetExamSchedule(
            [FromQuery] string? examId,
            [FromQuery] string? courseId,
            [FromQuery] string? timeSlotId,
            [FromQuery] string? classroomId,
            [FromQuery] int? semester,
            [FromQuery] int? year)
        {
            var searchParams = new ExamScheduleSearchParams
            {
                ExamId = examId,
                CourseId = courseId,
                TimeSlotId = timeSlotId,
                ClassroomId = classroomId,
                Semester = semester,
                Year = year
            };

            return await _examService.GetExamScheduleListAsync(searchParams);
        }

        /// <summary>
        /// 测试方法 - 验证实体映射和数据查询
        /// </summary>
        [HttpGet("test")]
        public async Task<ApiResult> TestQuery()
        {
            try
            {
                Console.WriteLine("=== 开始全面测试考试安排数据 ===");
                var testResults = new Dictionary<string, object>();

                // 测试1: 数据库连接测试
                try
                {
                    var connectionTest = await _db.Ado.GetIntAsync("SELECT 1 FROM DUAL");
                    testResults["ConnectionTest"] = "SUCCESS";
                    Console.WriteLine("数据库连接测试: 成功");
                }
                catch (Exception connEx)
                {
                    testResults["ConnectionTest"] = $"FAILED: {connEx.Message}";
                    Console.WriteLine($"数据库连接测试失败: {connEx.Message}");
                }

                // 测试2: 表存在性检查
                try
                {
                    var tableExistsQuery = @"SELECT COUNT(*) FROM USER_TABLES WHERE TABLE_NAME = 'EXAMS'";
                    var tableExists = await _db.Ado.GetIntAsync(tableExistsQuery);
                    
                    var schemaTableQuery = @"SELECT COUNT(*) FROM ALL_TABLES WHERE OWNER = 'SCHEDULE' AND TABLE_NAME = 'EXAMS'";
                    var schemaTableExists = await _db.Ado.GetIntAsync(schemaTableQuery);
                    
                    testResults["TableExistsCheck"] = new
                    {
                        CurrentUserTable = tableExists > 0,
                        ScheduleSchemaTable = schemaTableExists > 0
                    };
                    
                    Console.WriteLine($"表存在性检查: 当前用户下={tableExists > 0}, SCHEDULE模式下={schemaTableExists > 0}");
                }
                catch (Exception tableEx)
                {
                    testResults["TableExistsCheck"] = $"FAILED: {tableEx.Message}";
                    Console.WriteLine($"表存在性检查失败: {tableEx.Message}");
                }

                // 测试3: 直接SQL查询总数
                try
                {
                    var countSql = "SELECT COUNT(*) FROM SCHEDULE.EXAMS";
                    var totalCount = await _db.Ado.GetIntAsync(countSql);
                    testResults["DirectSqlCount"] = totalCount;
                    Console.WriteLine($"直接SQL查询总记录数: {totalCount}");
                }
                catch (Exception countEx)
                {
                    testResults["DirectSqlCount"] = $"FAILED: {countEx.Message}";
                    Console.WriteLine($"直接SQL计数失败: {countEx.Message}");
                }

                // 测试4: SqlSugar实体查询
                try
                {
                    var entityQuery = _db.Queryable<Exams>();
                    var generateSql = entityQuery.ToSqlString();
                    Console.WriteLine($"SqlSugar生成的SQL: {generateSql}");
                    
                    var examEntities = await entityQuery.Take(3).ToListAsync();
                    var entityData = examEntities.Select(e => new
                    {
                        ExamId = e.ExamId ?? "",
                        CourseId = e.CourseId ?? "",
                        TimeSlotId = e.TimeSlotId ?? "",
                        ClassroomId = e.ClassroomId ?? "",
                        Semester = e.Semester,
                        Year = e.Year
                    }).ToList();
                    
                    testResults["EntityQuery"] = new
                    {
                        Count = examEntities.Count,
                        GeneratedSql = generateSql,
                        Data = entityData
                    };
                    
                    Console.WriteLine($"SqlSugar实体查询结果数量: {examEntities.Count}");
                }
                catch (Exception entityEx)
                {
                    testResults["EntityQuery"] = $"FAILED: {entityEx.Message}";
                    Console.WriteLine($"SqlSugar实体查询失败: {entityEx.Message}");
                }

                Console.WriteLine("=== 全面测试完成 ===");
                
                return ResultHelper.Success(new
                {
                    Message = "考试安排综合测试完成",
                    TestResults = testResults,
                    TestTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"测试过程异常: {ex.Message}");
                Console.WriteLine($"异常堆栈: {ex.StackTrace}");
                return ResultHelper.Error($"测试失败: {ex.Message}");
            }
        }
    }
}