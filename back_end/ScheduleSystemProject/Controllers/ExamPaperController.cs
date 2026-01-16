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
    public class ExamPaperController : BaseController
    {
        private readonly IExamPaperService _examPaperService;
        private readonly ISqlSugarClient _db;

        public ExamPaperController(IExamPaperService examPaperService, ISqlSugarClient db)
        {
            _examPaperService = examPaperService;
            _db = db;
        }

        /// <summary>
        /// 获取试卷列表
        /// </summary>
        /// <param name="examId">考试ID</param>
        /// <param name="comment">特殊情况说明</param>
        /// <returns>试卷列表</returns>
        [HttpGet("list")]
        public async Task<ApiResult> GetExamPaperList(
            [FromQuery] string? examId,
            [FromQuery] string? comment)
        {
            var searchParams = new ExamPaperSearchParams
            {
                ExamId = examId,
                Comment = comment
            };

            return await _examPaperService.GetExamPaperListAsync(searchParams);
        }

        /// <summary>
        /// 获取试卷详情
        /// </summary>
        /// <param name="examId">考试ID</param>
        /// <returns>试卷详情</returns>
        [HttpGet("detail/{examId}")]
        public async Task<ApiResult> GetExamPaperDetail(string examId)
        {
            return await _examPaperService.GetExamPaperDetailAsync(examId);
        }

        /// <summary>
        /// 下载试卷文件
        /// </summary>
        /// <param name="examId">考试ID</param>
        /// <returns>试卷文件</returns>
        [HttpGet("download/{examId}")]
        public async Task<ApiResult> DownloadExamPaper(string examId)
        {
            return await _examPaperService.DownloadExamPaperAsync(examId);
        }

        /// <summary>
        /// 测试方法 - 验证实体映射和数据查询
        /// </summary>
        [HttpGet("test")]
        public async Task<ApiResult> TestQuery()
        {
            try
            {
                Console.WriteLine("=== 开始全面测试试卷数据 ===");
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
                    var tableExistsQuery = @"SELECT COUNT(*) FROM USER_TABLES WHERE TABLE_NAME = 'EXAM_PAPERS'";
                    var tableExists = await _db.Ado.GetIntAsync(tableExistsQuery);
                    
                    var schemaTableQuery = @"SELECT COUNT(*) FROM ALL_TABLES WHERE OWNER = 'SCHEDULE' AND TABLE_NAME = 'EXAM_PAPERS'";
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
                    var countSql = "SELECT COUNT(*) FROM SCHEDULE.EXAM_PAPERS";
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
                    var entityQuery = _db.Queryable<ExamPaper>();
                    var generateSql = entityQuery.ToSqlString();
                    Console.WriteLine($"SqlSugar生成的SQL: {generateSql}");
                    
                    var paperEntities = await entityQuery.Take(3).ToListAsync();
                    var entityData = paperEntities.Select(p => new
                    {
                        ExamId = p.ExamId ?? "",
                        HasPaper = p.Paper != null,
                        PaperSize = p.Paper?.Length ?? 0,
                        Comment = p.Comment ?? ""
                    }).ToList();
                    
                    testResults["EntityQuery"] = new
                    {
                        Count = paperEntities.Count,
                        GeneratedSql = generateSql,
                        Data = entityData
                    };
                    
                    Console.WriteLine($"SqlSugar实体查询结果数量: {paperEntities.Count}");
                }
                catch (Exception entityEx)
                {
                    testResults["EntityQuery"] = $"FAILED: {entityEx.Message}";
                    Console.WriteLine($"SqlSugar实体查询失败: {entityEx.Message}");
                }

                Console.WriteLine("=== 全面测试完成 ===");
                
                return ResultHelper.Success(new
                {
                    Message = "综合测试完成",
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