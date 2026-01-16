using Microsoft.AspNetCore.Mvc;
using Interface;
using Model.Dto.ExamDelay;
using Model.Other;
using WebAPI.Controllers;
using SqlSugar;
using Model.Entitys;

namespace ScheduleSystemProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExamDelayController : BaseController
    {
        private readonly IExamDelayService _examDelayService;
        private readonly ISqlSugarClient _db;

        public ExamDelayController(IExamDelayService examDelayService, ISqlSugarClient db)
        {
            _examDelayService = examDelayService;
            _db = db;
        }

        /// <summary>
        /// 获取缓考申请列表
        /// </summary>
        /// <param name="applyId">申请ID</param>
        /// <param name="studentId">学生ID</param>
        /// <param name="courseId">课程ID</param>
        /// <param name="state">处理状态</param>
        /// <returns>缓考申请列表</returns>
        [HttpGet("list")]
        public async Task<ApiResult> GetExamDelayList(
            [FromQuery] string? applyId,
            [FromQuery] string? studentId,
            [FromQuery] string? courseId,
            [FromQuery] string? state)
        {
            var searchParams = new ExamDelayHandleSearchParams
            {
                ApplyId = applyId,
                StudentId = studentId,
                CourseId = courseId,
                State = state
            };

            return await _examDelayService.GetExamDelayListAsync(searchParams);
        }

        /// <summary>
        /// 测试方法 - 验证实体映射和数据查询
        /// </summary>
        [HttpGet("test")]
        public async Task<ApiResult> TestQuery()
        {
            try
            {
                Console.WriteLine("=== 开始全面测试缓考申请数据 ===");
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
                    var tableExistsQuery = @"SELECT COUNT(*) FROM USER_TABLES WHERE TABLE_NAME = 'EXAM_DELAY_APPLY_STOA'";
                    var tableExists = await _db.Ado.GetIntAsync(tableExistsQuery);
                    
                    var schemaTableQuery = @"SELECT COUNT(*) FROM ALL_TABLES WHERE OWNER = 'SCHEDULE' AND TABLE_NAME = 'EXAM_DELAY_APPLY_STOA'";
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
                    var countSql = "SELECT COUNT(*) FROM SCHEDULE.EXAM_DELAY_APPLY_STOA";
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
                    var entityQuery = _db.Queryable<ExamDelayApply>();
                    var generateSql = entityQuery.ToSqlString();
                    Console.WriteLine($"SqlSugar生成的SQL: {generateSql}");
                    
                    var examDelayEntities = await entityQuery.Take(3).ToListAsync();
                    var entityData = examDelayEntities.Select(e => new
                    {
                        ApplyId = e.ApplyId ?? "",
                        StudentId = e.StudentId ?? "",
                        CourseId = e.CourseId ?? "",
                        State = e.State ?? "",
                        ApplyDate = e.ApplyDate.ToString("yyyy-MM-dd HH:mm:ss")
                    }).ToList();
                    
                    testResults["EntityQuery"] = new
                    {
                        Count = examDelayEntities.Count,
                        GeneratedSql = generateSql,
                        Data = entityData
                    };
                    
                    Console.WriteLine($"SqlSugar实体查询结果数量: {examDelayEntities.Count}");
                }
                catch (Exception entityEx)
                {
                    testResults["EntityQuery"] = $"FAILED: {entityEx.Message}";
                    Console.WriteLine($"SqlSugar实体查询失败: {entityEx.Message}");
                }

                Console.WriteLine("=== 全面测试完成 ===");
                
                return ResultHelper.Success(new
                {
                    Message = "缓考申请综合测试完成",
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

        /// <summary>
        /// 批量同意缓考申请
        /// </summary>
        /// <param name="params">批量操作参数</param>
        /// <returns>操作结果</returns>
        [HttpPost("batchApprove")]
        public async Task<ApiResult> BatchApprove([FromBody] ExamDelayBatchParams @params)
        {
            return await _examDelayService.BatchApproveAsync(@params.Ids);
        }

        /// <summary>
        /// 批量拒绝缓考申请
        /// </summary>
        /// <param name="params">批量操作参数</param>
        /// <returns>操作结果</returns>
        [HttpPost("batchReject")]
        public async Task<ApiResult> BatchReject([FromBody] ExamDelayBatchParams @params)
        {
            return await _examDelayService.BatchRejectAsync(@params.Ids);
        }

        /// <summary>
        /// 同意单个缓考申请
        /// </summary>
        /// <param name="params">单个操作参数</param>
        /// <returns>操作结果</returns>
        [HttpPost("approve")]
        public async Task<ApiResult> Approve([FromBody] ExamDelaySingleParams @params)
        {
            return await _examDelayService.ApproveAsync(@params.Id, @params.ReviewComments, @params.ReviewerId);
        }

        /// <summary>
        /// 拒绝单个缓考申请
        /// </summary>
        /// <param name="params">单个操作参数</param>
        /// <returns>操作结果</returns>
        [HttpPost("reject")]
        public async Task<ApiResult> Reject([FromBody] ExamDelaySingleParams @params)
        {
            return await _examDelayService.RejectAsync(@params.Id, @params.ReviewComments, @params.ReviewerId);
        }
    }
}