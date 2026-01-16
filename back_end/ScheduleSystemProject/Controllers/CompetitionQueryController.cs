using Microsoft.AspNetCore.Mvc;
using Interface;
using Model.Dto.Competition;
using Model.Other;
using Model.Dto.CompetitionQuery;

namespace ScheduleSystemProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CompetitionQueryController : ControllerBase
    {
        private readonly ICompetitionQueryService _competitionQueryService;

        public CompetitionQueryController(ICompetitionQueryService competitionQueryService)
        {
            _competitionQueryService = competitionQueryService;
        }

        /// <summary>
        /// 竞赛查询
        /// </summary>
        [HttpGet("query")]
        public async Task<ApiResult> QueryCompetitions([FromQuery] CompetitionQuerySearchParams searchParams)
        {
            try
            {
                Console.WriteLine("=== CompetitionQueryController.QueryCompetitions 开始 ===");
                Console.WriteLine($"查询参数: {System.Text.Json.JsonSerializer.Serialize(searchParams)}");

                var result = await _competitionQueryService.QueryCompetitionsAsync(searchParams);
                
                Console.WriteLine("=== CompetitionQueryController.QueryCompetitions 完成 ===");
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"竞赛查询控制器异常: {ex.Message}");
                return ResultHelper.Error($"竞赛查询失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 竞赛查询测试（不需要认证）
        /// </summary>
        [HttpGet("query-test")]
        public async Task<ApiResult> QueryCompetitionsTest([FromQuery] CompetitionQuerySearchParams searchParams)
        {
            try
            {
                Console.WriteLine("=== CompetitionQueryController.QueryCompetitionsTest 开始 ===");
                Console.WriteLine($"测试查询参数: {System.Text.Json.JsonSerializer.Serialize(searchParams)}");

                var result = await _competitionQueryService.QueryCompetitionsTestAsync(searchParams);
                
                Console.WriteLine("=== CompetitionQueryController.QueryCompetitionsTest 完成 ===");
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"竞赛查询测试控制器异常: {ex.Message}");
                return ResultHelper.Error($"竞赛查询测试失败: {ex.Message}");
            }
        }
    }
}
