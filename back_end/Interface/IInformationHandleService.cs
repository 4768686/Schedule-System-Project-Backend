
using Model.Dto.InformationApply;
using Model.Other;

namespace Interface
{
    public interface IInformationHandleService
    {
        /// <summary>
        /// 获取待审核申请列表
        /// </summary>
        Task<List<InformationApplyRes>> GetPendingApplications();

        /// <summary>
        /// 审核消息申请
        /// </summary>
        Task<ApiResult> ReviewApplication(InformationHandleReq req, string reviewerId);

        /// <summary>
        /// 批量删除已审核记录
        /// </summary>
        Task<ApiResult> BulkDeleteReviewedApplications(List<string> applyIds);
    }
}
