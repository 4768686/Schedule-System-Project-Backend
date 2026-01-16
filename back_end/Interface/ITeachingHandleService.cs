// 数据库课程设计（后端）/ScheduleSystemProject/back_end/Interface/ITeachingHandleService.cs

using Model.Dto.TeachingHandle;
using Model.Dto.TeachingApply;
using Model.Other;

namespace Interface
{
    public interface ITeachingHandleService
    {
        /// <summary>
        /// 获取待处理的申请列表（管理员用）
        /// </summary>
        /// <param name="searchReq"></param>
        /// <returns></returns>
        Task<List<TeachingApplyRes>> GetPendingApplyList(TeachingHandleSearchReq searchReq);

        /// <summary>
        /// 同意申请
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        Task<ApiResult> ApproveTeachingApply(ApproveTeachingApplyReq req);

        /// <summary>
        /// 拒绝申请
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        Task<ApiResult> RejectTeachingApply(RejectTeachingApplyReq req);

        /// <summary>
        /// 批量同意申请
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        Task<ApiResult> BatchApproveTeachingApply(BatchProcessTeachingApplyReq req);

        /// <summary>
        /// 批量拒绝申请
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        Task<ApiResult> BatchRejectTeachingApply(BatchProcessTeachingApplyReq req);

        /// <summary>
        /// 删除申请记录
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        Task<ApiResult> DeleteTeachingApply(DeleteTeachingApplyReq req);

        /// <summary>
        /// 批量删除申请记录
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        Task<ApiResult> BatchDeleteTeachingApply(BatchDeleteTeachingApplyReq req);
    }
}