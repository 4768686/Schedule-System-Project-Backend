using Model.Dto.Competition;
using Model.Dto.CompetitionQuery;
using Model.Other;

namespace Interface
{
    public interface ICompetitionQueryService
    {
        /// <summary>
        /// 竞赛查询 - 学生端功能
        /// </summary>
        Task<ApiResult> QueryCompetitionsAsync(CompetitionQuerySearchParams searchParams);
        
        /// <summary>
        /// 竞赛查询测试（不需要认证）
        /// </summary>
        Task<ApiResult> QueryCompetitionsTestAsync(CompetitionQuerySearchParams searchParams);
    }
}
