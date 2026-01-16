using Microsoft.AspNetCore.Mvc;
using Interface;
using Model.Dto.Instructor;
using Model.Other;
using WebAPI.Controllers;
using SqlSugar;
using Model.Entitys;

namespace ScheduleSystemProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InstructorController : BaseController
    {
        private readonly IInstructorService _instructorService;
        private readonly ISqlSugarClient _db;

        public InstructorController(IInstructorService instructorService, ISqlSugarClient db)
        {
            _instructorService = instructorService;
            _db = db;
        }

        /// <summary>
        /// 获取导师申请列表
        /// </summary>
        /// <param name="applyId">申请ID</param>
        /// <param name="teacherId">教师ID</param>
        /// <param name="finalDecision">最终决定</param>
        /// <returns>导师申请列表</returns>
        [HttpGet("list")]
        public async Task<ApiResult> GetInstructorApplyList(
            [FromQuery] string? applyId,
            [FromQuery] string? teacherId,
            [FromQuery] string? finalDecision)
        {
            var searchParams = new InstructorHandleSearchParams
            {
                ApplyId = applyId,
                TeacherId = teacherId,
                FinalDecision = finalDecision
            };

            return await _instructorService.GetInstructorApplyListAsync(searchParams);
        }

        /// <summary>
        /// 测试方法 - 验证实体映射和数据查询
        /// </summary>
        [HttpGet("test")]
        public async Task<ApiResult> TestQuery()
        {
            try
            {
                Console.WriteLine("=== 开始全面测试导师申请数据 ===");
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
                    var tableExistsQuery = @"SELECT COUNT(*) FROM USER_TABLES WHERE TABLE_NAME = 'INSTRUCTOR_APPLY'";
                    var tableExists = await _db.Ado.GetIntAsync(tableExistsQuery);
                    
                    var schemaTableQuery = @"SELECT COUNT(*) FROM ALL_TABLES WHERE OWNER = 'SCHEDULE' AND TABLE_NAME = 'INSTRUCTOR_APPLY'";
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
                    var countSql = "SELECT COUNT(*) FROM SCHEDULE.INSTRUCTOR_APPLY";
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
                    var entityQuery = _db.Queryable<InstructorApply>();
                    var generateSql = entityQuery.ToSqlString();
                    Console.WriteLine($"SqlSugar生成的SQL: {generateSql}");
                    
                    var instructorEntities = await entityQuery.Take(3).ToListAsync();
                    var entityData = instructorEntities.Select(i => new
                    {
                        ApplyId = i.ApplyId ?? "",
                        TeacherId = i.TeacherId ?? "",
                        Information = i.Information ?? "",
                        FinalDecision = i.FinalDecision ?? "",
                        ApplyTime = i.ApplyTime.ToString("yyyy-MM-dd HH:mm:ss")
                    }).ToList();
                    
                    testResults["EntityQuery"] = new
                    {
                        Count = instructorEntities.Count,
                        GeneratedSql = generateSql,
                        Data = entityData
                    };
                    
                    Console.WriteLine($"SqlSugar实体查询结果数量: {instructorEntities.Count}");
                }
                catch (Exception entityEx)
                {
                    testResults["EntityQuery"] = $"FAILED: {entityEx.Message}";
                    Console.WriteLine($"SqlSugar实体查询失败: {entityEx.Message}");
                }

                Console.WriteLine("=== 全面测试完成 ===");
                
                return ResultHelper.Success(new
                {
                    Message = "导师申请综合测试完成",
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
        /// 批量同意导师申请
        /// </summary>
        /// <param name="params">批量操作参数</param>
        /// <returns>操作结果</returns>
        [HttpPost("batchApprove")]
        public async Task<ApiResult> BatchApprove([FromBody] InstructorBatchParams @params)
        {
            return await _instructorService.BatchApproveAsync(@params.Ids);
        }

        /// <summary>
        /// 批量拒绝导师申请
        /// </summary>
        /// <param name="params">批量操作参数</param>
        /// <returns>操作结果</returns>
        [HttpPost("batchReject")]
        public async Task<ApiResult> BatchReject([FromBody] InstructorBatchParams @params)
        {
            return await _instructorService.BatchRejectAsync(@params.Ids);
        }

        /// <summary>
        /// 同意单个导师申请
        /// </summary>
        /// <param name="params">单个操作参数</param>
        /// <returns>操作结果</returns>
        [HttpPost("approve")]
        public async Task<ApiResult> Approve([FromBody] InstructorSingleParams @params)
        {
            return await _instructorService.ApproveAsync(@params.Id, @params.ReviewComments, @params.ReviewerId);
        }

        /// <summary>
        /// 拒绝单个导师申请
        /// </summary>
        /// <param name="params">单个操作参数</param>
        /// <returns>操作结果</returns>
        [HttpPost("reject")]
        public async Task<ApiResult> Reject([FromBody] InstructorSingleParams @params)
        {
            return await _instructorService.RejectAsync(@params.Id, @params.ReviewComments, @params.ReviewerId);
        }
    }
}