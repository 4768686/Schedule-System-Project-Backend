using Microsoft.AspNetCore.Mvc;
using Interface;
using Model.Dto.Competition;
using Model.Other;
using Model.Dto.CompetitionApply;

namespace ScheduleSystemProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CompetitionApplyController : ControllerBase
    {
        private readonly ICompetitionApplyService _competitionApplyService;

        public CompetitionApplyController(ICompetitionApplyService competitionApplyService)
        {
            _competitionApplyService = competitionApplyService;
        }

        /// <summary>
        /// 提交竞赛申请（学生选择已有竞赛报名）
        /// </summary>
        [HttpPost("apply")]
        public async Task<ApiResult> SubmitCompetitionApply([FromBody] CompetitionApplyReq req)
        {
            try
            {
                Console.WriteLine("=== CompetitionApplyController.SubmitCompetitionApply 开始 ===");
                Console.WriteLine($"申请参数: {System.Text.Json.JsonSerializer.Serialize(req)}");

                var result = await _competitionApplyService.SubmitCompetitionApplyAsync(req);

                Console.WriteLine("=== CompetitionApplyController.SubmitCompetitionApply 完成 ===");
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"提交竞赛申请控制器异常: {ex.Message}");
                return ResultHelper.Error($"申请提交失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 提交竞赛发布申请（教师申请举办新竞赛）
        /// </summary>
        [HttpPost("publish")]
        public async Task<ApiResult> SubmitCompetitionPublishApply([FromBody] dynamic req)
        {
            try
            {
                Console.WriteLine("=== CompetitionApplyController.SubmitCompetitionPublishApply 开始 ===");
                Console.WriteLine($"竞赛发布申请参数: {System.Text.Json.JsonSerializer.Serialize(req)}");

                var result = await _competitionApplyService.SubmitCompetitionPublishApplyAsync(req);

                Console.WriteLine("=== CompetitionApplyController.SubmitCompetitionPublishApply 完成 ===");
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"提交竞赛发布申请控制器异常: {ex.Message}");
                return ResultHelper.Error($"竞赛发布申请提交失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 教师为学生报名参加竞赛
        /// </summary>
        [HttpPost("applyForStudent")]
        public async Task<ApiResult> ApplyForStudent([FromBody] TeacherApplyForStudentReq req)
        {
            try
            {
                Console.WriteLine("=== CompetitionApplyController.ApplyForStudent 开始 ===");
                Console.WriteLine($"教师为学生报名参数: {System.Text.Json.JsonSerializer.Serialize(req)}");

                var result = await _competitionApplyService.ApplyForStudentAsync(req);

                Console.WriteLine("=== CompetitionApplyController.ApplyForStudent 完成 ===");
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"教师为学生报名控制器异常: {ex.Message}");
                return ResultHelper.Error($"报名失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 获取教师的学生列表（状态为C的）
        /// </summary>
        [HttpGet("teacherStudents/{teacherId}")]
        public async Task<ApiResult> GetTeacherStudents(string teacherId)
        {
            try
            {
                Console.WriteLine("=== CompetitionApplyController.GetTeacherStudents 开始 ===");
                Console.WriteLine($"教师ID: {teacherId}");

                var result = await _competitionApplyService.GetTeacherStudentsAsync(teacherId);

                Console.WriteLine("=== CompetitionApplyController.GetTeacherStudents 完成 ===");
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"获取教师学生列表控制器异常: {ex.Message}");
                return ResultHelper.Error($"获取学生列表失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 获取可报名的竞赛列表（状态为已审核通过的）
        /// </summary>
        [HttpGet("availableCompetitions")]
        public async Task<ApiResult> GetAvailableCompetitions()
        {
            try
            {
                Console.WriteLine("=== CompetitionApplyController.GetAvailableCompetitions 开始 ===");

                var result = await _competitionApplyService.GetAvailableCompetitionsAsync();

                Console.WriteLine("=== CompetitionApplyController.GetAvailableCompetitions 完成 ===");
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"获取可报名竞赛列表控制器异常: {ex.Message}");
                return ResultHelper.Error($"获取竞赛列表失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 获取竞赛申请列表
        /// </summary>
        [HttpGet("apply/list")]
        public async Task<ApiResult> GetCompetitionApplyList([FromQuery] CompetitionApplySearchParams searchParams)
        {
            try
            {
                Console.WriteLine("=== CompetitionApplyController.GetCompetitionApplyList 开始 ===");
                Console.WriteLine($"查询参数: {System.Text.Json.JsonSerializer.Serialize(searchParams)}");

                var result = await _competitionApplyService.GetCompetitionApplyListAsync(searchParams);

                Console.WriteLine("=== CompetitionApplyController.GetCompetitionApplyList 完成 ===");
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"获取竞赛申请列表控制器异常: {ex.Message}");
                return ResultHelper.Error($"获取申请列表失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 撤回竞赛申请
        /// </summary>
        [HttpDelete("apply/{applyId}")]
        public async Task<ApiResult> WithdrawCompetitionApply(string applyId, [FromQuery] string userId, [FromQuery] string userType)
        {
            try
            {
                Console.WriteLine("=== CompetitionApplyController.WithdrawCompetitionApply 开始 ===");
                Console.WriteLine($"撤回参数: ApplyId={applyId}, UserId={userId}, UserType={userId}");

                var result = await _competitionApplyService.WithdrawCompetitionApplyAsync(applyId, userId, userType);

                Console.WriteLine("=== CompetitionApplyController.WithdrawCompetitionApply 完成 ===");
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"撤回竞赛申请控制器异常: {ex.Message}");
                return ResultHelper.Error($"申请撤回失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 撤回竞赛发布申请
        /// </summary>
        [HttpDelete("publish/{applyId}")]
        public async Task<ApiResult> WithdrawCompetitionPublishApply(string applyId, [FromQuery] string userId, [FromQuery] string userType)
        {
            try
            {
                Console.WriteLine("=== CompetitionApplyController.WithdrawCompetitionPublishApply 开始 ===");
                Console.WriteLine($"撤回竞赛发布申请参数: ApplyId={applyId}, UserId={userId}, UserType={userType}");

                var result = await _competitionApplyService.WithdrawCompetitionPublishApplyAsync(applyId, userId, userType);

                Console.WriteLine("=== CompetitionApplyController.WithdrawCompetitionPublishApply 完成 ===");
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"撤回竞赛发布申请控制器异常: {ex.Message}");
                return ResultHelper.Error($"竞赛发布申请撤回失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 删除竞赛申请（管理员/老师权限）
        /// </summary>
        [HttpDelete("apply/delete")]
        public async Task<ApiResult> DeleteCompetitionApply([FromBody] DeleteCompetitionApplyReq req)
        {
            try
            {
                Console.WriteLine("=== CompetitionApplyController.DeleteCompetitionApply 开始 ===");
                Console.WriteLine($"删除参数: {System.Text.Json.JsonSerializer.Serialize(req)}");

                var result = await _competitionApplyService.DeleteCompetitionApplyAsync(req);

                Console.WriteLine("=== CompetitionApplyController.DeleteCompetitionApply 完成 ===");
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"删除竞赛申请控制器异常: {ex.Message}");
                return ResultHelper.Error($"申请删除失败: {ex.Message}");
            }
        }
    }
}