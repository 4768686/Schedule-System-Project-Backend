using Model.Dto.CompetitionApply;
using Model.Other;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface
{
    public interface ICompetitionApplyService
    {
        /// <summary>
        /// 提交竞赛申请（学生选择已有竞赛报名）
        /// </summary>
        Task<ApiResult> SubmitCompetitionApplyAsync(CompetitionApplyReq req);

        /// <summary>
        /// 提交竞赛发布申请（教师申请举办新竞赛）
        /// </summary>
        Task<ApiResult> SubmitCompetitionPublishApplyAsync(dynamic req);

        /// <summary>
        /// 教师为学生报名参加竞赛
        /// </summary>
        Task<ApiResult> ApplyForStudentAsync(TeacherApplyForStudentReq req);

        /// <summary>
        /// 获取教师的学生列表（状态为C的）
        /// </summary>
        Task<ApiResult> GetTeacherStudentsAsync(string teacherId);

        /// <summary>
        /// 获取可报名的竞赛列表（状态为已审核通过的）
        /// </summary>
        Task<ApiResult> GetAvailableCompetitionsAsync();

        /// <summary>
        /// 获取竞赛申请列表
        /// </summary>
        Task<ApiResult> GetCompetitionApplyListAsync(CompetitionApplySearchParams searchParams);

        /// <summary>
        /// 撤回竞赛申请
        /// </summary>
        Task<ApiResult> WithdrawCompetitionApplyAsync(string applyId, string userId, string userType);

        /// <summary>
        /// 撤回竞赛发布申请
        /// </summary>
        Task<ApiResult> WithdrawCompetitionPublishApplyAsync(string applyId, string userId, string userType);

        /// <summary>
        /// 删除竞赛申请（管理员/老师权限）
        /// </summary>
        Task<ApiResult> DeleteCompetitionApplyAsync(DeleteCompetitionApplyReq req);

        /// <summary>
        /// 测试方法
        /// </summary>
        string TestMethod();

        /// <summary>
        /// 测试ID生成方法
        /// </summary>
        Task<string> TestIdGeneration();
    }
}