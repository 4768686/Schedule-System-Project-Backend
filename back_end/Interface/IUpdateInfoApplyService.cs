using Model.Dto.UpdateInformationApply;
using Model.Other;

namespace Interface
{
    public interface IUpdateInfoApplyService
    {
        /// <summary>
        /// 获取更新信息申请列表
        /// </summary>
        /// <param name="searchParams">搜索参数</param>
        /// <returns>申请列表</returns>
        Task<ApiResult> GetUpdateInfoApplyListAsync(UpdateInfoApplySearchParams searchParams);

        /// <summary>
        /// 获取更新信息申请详情
        /// </summary>
        /// <param name="applyId">申请ID</param>
        /// <returns>申请详情</returns>
        Task<ApiResult> GetUpdateInfoApplyDetailAsync(string applyId);

        /// <summary>
        /// 创建头像审批申请
        /// </summary>
        /// <param name="createParams">创建参数</param>
        /// <returns>操作结果</returns>
        Task<ApiResult> CreatePhotoApplyAsync(CreatePhotoApplyParams createParams);

        /// <summary>
        /// 审核更新信息申请
        /// </summary>
        /// <param name="reviewParams">审核参数</param>
        /// <returns>操作结果</returns>
        Task<ApiResult> ReviewUpdateInfoApplyAsync(ReviewUpdateInfoApplyParams reviewParams);

        /// <summary>
        /// 批量审核更新信息申请
        /// </summary>
        /// <param name="batchReviewParams">批量审核参数</param>
        /// <returns>操作结果</returns>
        Task<ApiResult> BatchReviewUpdateInfoApplyAsync(BatchReviewUpdateInfoApplyParams batchReviewParams);

        /// <summary>
        /// 删除更新信息申请
        /// </summary>
        /// <param name="applyId">申请ID</param>
        /// <returns>操作结果</returns>
        Task<ApiResult> DeleteUpdateInfoApplyAsync(string applyId);

        /// <summary>
        /// 批量删除更新信息申请
        /// </summary>
        /// <param name="applyIds">申请ID列表</param>
        /// <returns>操作结果</returns>
        Task<ApiResult> BatchDeleteUpdateInfoApplyAsync(List<string> applyIds);
    }
}