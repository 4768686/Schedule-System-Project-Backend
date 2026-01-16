using Model.Dto.ExamDelay;
using Model.Other;

namespace Interface
{
    public interface IExamDelayService
    {
        /// <summary>
        /// 获取缓考申请列表
        /// </summary>
        /// <param name="searchParams">搜索参数</param>
        /// <returns>缓考申请列表</returns>
        Task<ApiResult> GetExamDelayListAsync(ExamDelayHandleSearchParams searchParams);

        /// <summary>
        /// 批量同意缓考申请
        /// </summary>
        /// <param name="ids">申请ID列表</param>
        /// <returns>操作结果</returns>
        Task<ApiResult> BatchApproveAsync(List<string> ids);

        /// <summary>
        /// 批量拒绝缓考申请
        /// </summary>
        /// <param name="ids">申请ID列表</param>
        /// <returns>操作结果</returns>
        Task<ApiResult> BatchRejectAsync(List<string> ids);

        /// <summary>
        /// 同意单个缓考申请
        /// </summary>
        /// <param name="id">申请ID</param>
        /// <param name="reviewComments">审核意见</param>
        /// <param name="reviewerId">审核人ID</param>
        /// <returns>操作结果</returns>
        Task<ApiResult> ApproveAsync(string id, string reviewComments, int reviewerId);

        /// <summary>
        /// 拒绝单个缓考申请
        /// </summary>
        /// <param name="id">申请ID</param>
        /// <param name="reviewComments">审核意见</param>
        /// <param name="reviewerId">审核人ID</param>
        /// <returns>操作结果</returns>
        Task<ApiResult> RejectAsync(string id, string reviewComments, int reviewerId);
    }
}