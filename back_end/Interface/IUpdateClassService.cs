using Model.Dto.UpdateClass;
using Model.Other;

namespace Interface
{
    public interface IUpdateClassService
    {
        /// <summary>
        /// 获取授课申请列表
        /// </summary>
        /// <param name="searchParams">搜索参数</param>
        /// <returns>授课申请列表</returns>
        Task<ApiResult> GetUpdateClassListAsync(UpdateClassHandleSearchParams searchParams);

        /// <summary>
        /// 批量同意授课申请
        /// </summary>
        /// <param name="ids">申请ID列表</param>
        /// <returns>操作结果</returns>
        Task<ApiResult> BatchApproveAsync(List<string> ids);

        /// <summary>
        /// 批量拒绝授课申请
        /// </summary>
        /// <param name="ids">申请ID列表</param>
        /// <returns>操作结果</returns>
        Task<ApiResult> BatchRejectAsync(List<string> ids);

        /// <summary>
        /// 同意单个授课申请
        /// </summary>
        /// <param name="id">申请ID</param>
        /// <param name="reviewComments">审核意见</param>
        /// <param name="reviewerId">审核人ID</param>
        /// <returns>操作结果</returns>
        Task<ApiResult> ApproveAsync(string id, string reviewComments, int reviewerId);

        /// <summary>
        /// 拒绝单个授课申请
        /// </summary>
        /// <param name="id">申请ID</param>
        /// <param name="reviewComments">审核意见</param>
        /// <param name="reviewerId">审核人ID</param>
        /// <returns>操作结果</returns>
        Task<ApiResult> RejectAsync(string id, string reviewComments, int reviewerId);
    }
}