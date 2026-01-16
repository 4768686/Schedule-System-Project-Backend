using Model.Dto.DeferredApply;
using Model.Other;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Interface
{
    public interface IDeferredApplyService
    {
        /// <summary>
        /// 提交缓考申请
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        Task<ApiResult> SubmitDeferredApply(SubmitDeferredApplyReq req);

        /// <summary>
        /// 获取学生的缓考申请列表
        /// </summary>
        /// <param name="studentId"></param>
        /// <returns></returns>
        Task<List<DeferredApplyRes>> GetMyDeferredApplies(string studentId);
    }
}
