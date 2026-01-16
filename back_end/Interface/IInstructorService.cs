using Model.Dto.Instructor;
using Model.Other;

namespace Interface
{
    public interface IInstructorService
    {
        /// <summary>
        /// 获取导师申请列表
        /// </summary>
        /// <param name="searchParams">搜索参数</param>
        /// <returns>导师申请列表</returns>
        Task<ApiResult> GetInstructorApplyListAsync(InstructorHandleSearchParams searchParams);

        /// <summary>
        /// 批量同意导师申请
        /// </summary>
        /// <param name="ids">申请ID列表</param>
        /// <returns>操作结果</returns>
        Task<ApiResult> BatchApproveAsync(List<string> ids);

        /// <summary>
        /// 批量拒绝导师申请
        /// </summary>
        /// <param name="ids">申请ID列表</param>
        /// <returns>操作结果</returns>
        Task<ApiResult> BatchRejectAsync(List<string> ids);

        /// <summary>
        /// 同意单个导师申请
        /// </summary>
        /// <param name="id">申请ID</param>
        /// <param name="reviewComments">审核意见</param>
        /// <param name="reviewerId">审核人ID</param>
        /// <returns>操作结果</returns>
        Task<ApiResult> ApproveAsync(string id, string reviewComments, int reviewerId);

        /// <summary>
        /// 拒绝单个导师申请
        /// </summary>
        /// <param name="id">申请ID</param>
        /// <param name="reviewComments">审核意见</param>
        /// <param name="reviewerId">审核人ID</param>
        /// <returns>操作结果</returns>
        Task<ApiResult> RejectAsync(string id, string reviewComments, int reviewerId);
    }
}