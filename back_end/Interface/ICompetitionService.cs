using Model.Dto.Competition;
using Model.Other;

namespace Interface
{
    public interface ICompetitionService
    {
        /// <summary>
        /// 获取竞赛申请列表
        /// </summary>
        /// <param name="searchParams">搜索参数</param>
        /// <returns>竞赛列表</returns>
        Task<ApiResult> GetCompetitionListAsync(CompetitionHandleSearchParams searchParams);

        /// <summary>
        /// 批量同意竞赛申请
        /// </summary>
        /// <param name="ids">竞赛ID列表</param>
        /// <returns>操作结果</returns>
        Task<ApiResult> BatchApproveAsync(List<string> ids);

        /// <summary>
        /// 批量拒绝竞赛申请
        /// </summary>
        /// <param name="ids">竞赛ID列表</param>
        /// <returns>操作结果</returns>
        Task<ApiResult> BatchRejectAsync(List<string> ids);



        /// <summary>
        /// 同意单个竞赛申请
        /// </summary>
        /// <param name="id">竞赛ID</param>
        /// <param name="reviewComments">审核意见</param>
        /// <param name="reviewerId">审核人ID</param>
        /// <returns>操作结果</returns>
        Task<ApiResult> ApproveAsync(string id, string reviewComments, int reviewerId);

        /// <summary>
        /// 拒绝单个竞赛申请
        /// </summary>
        /// <param name="id">竞赛ID</param>
        /// <param name="reviewComments">审核意见</param>
        /// <param name="reviewerId">审核人ID</param>
        /// <returns>操作结果</returns>
        Task<ApiResult> RejectAsync(string id, string reviewComments, int reviewerId);


    }
} 