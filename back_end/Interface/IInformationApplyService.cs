using Model.Dto.InformationApply;
using Model.Other;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Interface
{
    public interface IInformationApplyService
    {
        /// <summary>
        /// 提交消息申请
        /// </summary>
        Task<ApiResult> SubmitInformationApply(InformationApplyReq req, string applicantId);

        /// <summary>
        /// 获取当前用户的消息申请列表
        /// </summary>
        Task<List<InformationApplyRes>> GetInformationApplyList(string applicantId);

        /// <summary>
        /// 撤回消息申请
        /// </summary>
        Task<ApiResult> WithdrawInformationApply(string infoApplyId, string applicantId);

        /// <summary>
        /// 批量删除已通过或已拒绝的消息申请
        /// </summary>
        Task<ApiResult> BatchDeleteInformationApply(List<string> infoApplyIds, string applicantId);
    }
}