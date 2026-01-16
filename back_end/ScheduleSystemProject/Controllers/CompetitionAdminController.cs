using Microsoft.AspNetCore.Mvc;
using Interface;
using Model.Dto.Competition;
using Model.Other;
using WebAPI.Controllers;
using SqlSugar;
using Model.Entitys;

namespace ScheduleSystemProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CompetitionAdminController : BaseController
    {
        private readonly ICompetitionService _competitionService;
        private readonly ISqlSugarClient _db;

        public CompetitionAdminController(ICompetitionService competitionService, ISqlSugarClient db)
        {
            _competitionService = competitionService;
            _db = db;
        }

        /// <summary>
        /// 获取竞赛申请列表 - 管理员功能
        /// </summary>
        /// <param name="contestId">竞赛ID</param>
        /// <param name="name">竞赛名称</param>
        /// <param name="grade">竞赛等级</param>
        /// <param name="state">处理状态</param>
        /// <returns>竞赛列表</returns>
        [HttpGet("list")]
        public async Task<ApiResult> GetCompetitionList(
            [FromQuery] string? contestId,
            [FromQuery] string? name,
            [FromQuery] string? grade,
            [FromQuery] string? state)
        {
            try
            {

                var searchParams = new CompetitionHandleSearchParams
                {
                    ContestId = contestId,
                    Name = name,
                    Grade = grade,
                    State = state
                };

                return await _competitionService.GetCompetitionListAsync(searchParams);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"获取竞赛申请列表异常: {ex.Message}");
                return ResultHelper.Error($"获取竞赛申请列表失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 批量同意竞赛申请 - 管理员功能
        /// </summary>
        /// <param name="params">批量操作参数</param>
        /// <returns>操作结果</returns>
        [HttpPost("batchApprove")]
        public async Task<ApiResult> BatchApprove([FromBody] CompetitionBatchParams @params)
        {
            try
            {
                return await _competitionService.BatchApproveAsync(@params.Ids);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"批量同意竞赛申请异常: {ex.Message}");
                return ResultHelper.Error($"批量同意竞赛申请失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 批量拒绝竞赛申请 - 管理员功能
        /// </summary>
        /// <param name="params">批量操作参数</param>
        /// <returns>操作结果</returns>
        [HttpPost("batchReject")]
        public async Task<ApiResult> BatchReject([FromBody] CompetitionBatchParams @params)
        {
            try
            {

                return await _competitionService.BatchRejectAsync(@params.Ids);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"批量拒绝竞赛申请异常: {ex.Message}");
                return ResultHelper.Error($"批量拒绝竞赛申请失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 同意单个竞赛申请 - 管理员功能
        /// </summary>
        /// <param name="params">单个操作参数</param>
        /// <returns>操作结果</returns>
        [HttpPost("approve")]
        public async Task<ApiResult> Approve([FromBody] CompetitionSingleParams @params)
        {
            try
            {
                return await _competitionService.ApproveAsync(@params.Id, @params.ReviewComments, @params.ReviewerId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"同意竞赛申请异常: {ex.Message}");
                return ResultHelper.Error($"同意竞赛申请失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 拒绝单个竞赛申请 - 管理员功能
        /// </summary>
        /// <param name="params">单个操作参数</param>
        /// <returns>操作结果</returns>
        [HttpPost("reject")]
        public async Task<ApiResult> Reject([FromBody] CompetitionSingleParams @params)
        {
            try
            {
                return await _competitionService.RejectAsync(@params.Id, @params.ReviewComments, @params.ReviewerId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"拒绝竞赛申请异常: {ex.Message}");
                return ResultHelper.Error($"拒绝竞赛申请失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 测试方法 - 验证实体映射和数据查询
        /// </summary>
        [HttpGet("test")]
        public async Task<ApiResult> TestQuery()
        {
            try
            {
                Console.WriteLine("=== 开始全面测试竞赛数据 ===");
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
                    var tableExistsQuery = @"SELECT COUNT(*) FROM USER_TABLES WHERE TABLE_NAME = 'CONTEST'";
                    var tableExists = await _db.Ado.GetIntAsync(tableExistsQuery);
                    
                    var schemaTableQuery = @"SELECT COUNT(*) FROM ALL_TABLES WHERE OWNER = 'SCHEDULE' AND TABLE_NAME = 'CONTEST'";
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
                    var countSql = "SELECT COUNT(*) FROM CONTEST";
                    var totalCount = await _db.Ado.GetIntAsync(countSql);
                    testResults["DirectSqlCount"] = totalCount;
                    Console.WriteLine($"直接SQL查询总记录数: {totalCount}");
                }
                catch (Exception countEx)
                {
                    testResults["DirectSqlCount"] = $"FAILED: {countEx.Message}";
                    Console.WriteLine($"直接SQL计数失败: {countEx.Message}");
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
