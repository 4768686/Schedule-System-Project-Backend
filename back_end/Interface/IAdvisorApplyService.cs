using Model.Dto.AdvisorApply;

namespace Interface
{
    /// <summary>
    /// 导师申请服务接口
    /// </summary>
    public interface IAdvisorApplyService
    {
        /// <summary>
        /// 获取导师申请列表
        /// </summary>
        /// <param name="req">查询参数</param>
        /// <returns>申请列表</returns>
        Task<List<AdvisorApplyRes>> GetAdvisorApplyListAsync(AdvisorApplyQueryReq req);

        /// <summary>
        /// 提交导师申请
        /// </summary>
        /// <param name="req">申请参数</param>
        /// <returns>申请结果</returns>
        Task<bool> SubmitAdvisorApplyAsync(AdvisorApplySubmitReq req);

        /// <summary>
        /// 撤回导师申请
        /// </summary>
        /// <param name="applyId">申请ID</param>
        /// <returns>撤回结果</returns>
        Task<bool> WithdrawAdvisorApplyAsync(string applyId);

        /// <summary>
        /// 审核导师申请
        /// </summary>
        /// <param name="req">审核参数</param>
        /// <returns>审核结果</returns>
        Task<bool> ReviewAdvisorApplyAsync(AdvisorApplyReviewReq req);
    }
}
