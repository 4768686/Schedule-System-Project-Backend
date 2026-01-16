// 数据库课程设计（后端）/ScheduleSystemProject/back_end/Interface/ITeachingApplyService.cs

using Model.Dto.TeachingApply;
using Model.Other;

namespace Interface
{
    public interface ITeachingApplyService
    {
        /// <summary>
        /// 获取所有可申请课程列表
        /// </summary>
        /// <returns></returns>
        Task<List<CourseInfoRes>> GetAvailableCourses();

        /// <summary>
        /// 获取教师的申请列表
        /// </summary>
        /// <param name="searchReq"></param>
        /// <returns></returns>
        Task<List<TeachingApplyRes>> GetTeachingApplyList(TeachingApplySearchReq searchReq);

        /// <summary>
        /// 提交教师授课申请
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        Task<ApiResult> SubmitTeachingApply(SubmitTeachingApplyReq req);

        /// <summary>
        /// 批量提交申请
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        Task<ApiResult> BatchSubmitTeachingApply(BatchSubmitTeachingApplyReq req);

        /// <summary>
        /// 撤回申请
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        Task<ApiResult> WithdrawTeachingApply(WithdrawTeachingApplyReq req);

        /// <summary>
        /// 检查教师是否已申请某课程
        /// </summary>
        /// <param name="teacherId"></param>
        /// <param name="courseId"></param>
        /// <returns></returns>
        Task<bool> IsAlreadyApplied(string teacherId, string courseId);
    }
}