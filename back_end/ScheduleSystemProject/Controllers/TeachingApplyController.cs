// 数据库课程设计（后端）/ScheduleSystemProject/back_end/ScheduleSystemProject/Controllers/TeachingApplyController.cs

using Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model.Dto.TeachingApply;
using Model.Other;


using Microsoft.AspNetCore.Http;

using Model.Dto.Login;
using Model.Dto.User;

using SqlSugar;
using WebAPI.Config;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/teachingapply")]
    [Authorize] // 需要登录才能访问
    public class TeachingApplyController : BaseController
    {
        private readonly ILogger<TeachingApplyController> _logger;
        private readonly ITeachingApplyService _teachingApplyService;

        public TeachingApplyController(ILogger<TeachingApplyController> logger, ITeachingApplyService teachingApplyService)
        {
            _logger = logger;
            _teachingApplyService = teachingApplyService;
        }

        /// <summary>
        /// 获取所有可申请课程列表
        /// </summary>
        /// <returns></returns>
        [HttpGet("courses")]
        public async Task<ApiResult> GetCourses()
        {
            try
            {
                //_logger.LogInformation("[TeachingApplyController] GetCourses start");
                var courses = await _teachingApplyService.GetAvailableCourses();
                //_logger.LogInformation("[TeachingApplyController] GetCourses done, count={Count}", courses?.Count ?? 0);
                return ResultHelper.Success(courses);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[TeachingApplyController] 获取课程列表失败: {Message}", ex.Message);
                return ResultHelper.Error("获取课程列表失败");
            }
        }

        /// <summary>
        /// 获取申请列表
        /// </summary>
        /// <param name="searchReq"></param>
        /// <returns></returns>
        [HttpGet("list")]
        public async Task<ApiResult> GetApplyList([FromQuery] TeachingApplySearchReq searchReq)
        {
            try
            {
                // 只返回当前登录教师的申请记录
                var currentUserId = User?.FindFirst("ID")?.Value?.Trim();
                _logger.LogInformation("[TeachingApplyController] GetApplyList with currentUserId={CurrentUserId}, incoming.TeacherId={TeacherId}", currentUserId, searchReq?.TeacherId);
                if (!string.IsNullOrWhiteSpace(currentUserId))
                {
                    searchReq.TeacherId = currentUserId;
                }
                var applies = await _teachingApplyService.GetTeachingApplyList(searchReq);
                _logger.LogInformation("[TeachingApplyController] GetApplyList done, resultCount={Count}", applies?.Count ?? 0);
                return ResultHelper.Success(applies);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[TeachingApplyController] 获取申请列表失败: {Message}", ex.Message);
                return ResultHelper.Error("获取申请列表失败");
            }
        }

        /// <summary>
        /// 提交授课申请
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        [HttpPost("submit")]
        public async Task<ApiResult> SubmitApply([FromBody] SubmitTeachingApplyReq req)
        {
            try
            {
                _logger.LogInformation("submit start");
                if (!ModelState.IsValid)
                {
                    return ResultHelper.Error("参数验证失败");
                }
                _logger.LogInformation("submit middle");

                var result = await _teachingApplyService.SubmitTeachingApply(req);
                
                return result;
               
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "提交申请失败");
                return ResultHelper.Error("提交申请失败");
            }
        }

        /// <summary>
        /// 批量提交申请
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        [HttpPost("batchsubmit")]
        public async Task<ApiResult> BatchSubmitApply([FromBody] BatchSubmitTeachingApplyReq req)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return ResultHelper.Error("参数验证失败");
                }

                var result = await _teachingApplyService.BatchSubmitTeachingApply(req);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "批量提交申请失败");
                return ResultHelper.Error("批量提交申请失败");
            }
        }

        /// <summary>
        /// 撤回申请
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        [HttpPost("withdraw")]
        public async Task<ApiResult> WithdrawApply([FromBody] WithdrawTeachingApplyReq req)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return ResultHelper.Error("参数验证失败");
                }

                var result = await _teachingApplyService.WithdrawTeachingApply(req);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "撤回申请失败");
                return ResultHelper.Error("撤回申请失败");
            }
        }

        /// <summary>
        /// 检查是否已申请某课程
        /// </summary>
        /// <param name="teacherId"></param>
        /// <param name="courseId"></param>
        /// <returns></returns>
        [HttpGet("check/{teacherId}/{courseId}")]
        public async Task<ApiResult> CheckApplied(string teacherId, string courseId)
        {
            try
            {
                var isApplied = await _teachingApplyService.IsAlreadyApplied(teacherId, courseId);
                return ResultHelper.Success(new { IsApplied = isApplied });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "检查申请状态失败");
                return ResultHelper.Error("检查申请状态失败");
            }
        }
    }
}