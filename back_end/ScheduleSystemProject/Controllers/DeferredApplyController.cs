using Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Model.Dto.DeferredApply;
using Model.Other;
using System;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Config;
using WebAPI.Controllers;

namespace ScheduleSystemProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DeferredApplyController : BaseController
    {
        private readonly IDeferredApplyService _deferredApplyService;
        private readonly ILogger<DeferredApplyController> _logger;

        public DeferredApplyController(IDeferredApplyService deferredApplyService, ILogger<DeferredApplyController> logger)
        {
            _deferredApplyService = deferredApplyService;
            _logger = logger;
        }

        /// <summary>
        /// 提交缓考申请
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        [HttpPost("submit")]
        public async Task<ApiResult> SubmitDeferredApply([FromBody] SubmitDeferredApplyReq req)
        {
            try
            {
                _logger.LogInformation("[DeferredApplyController] SubmitDeferredApply start, StudentId={StudentId}, CourseId={CourseId}", 
                    req?.StudentId, req?.CourseId);

                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("参数验证失败: {ModelState}", string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)));
                    return ResultHelper.Error("参数验证失败");
                }

                var result = await _deferredApplyService.SubmitDeferredApply(req);
                
                _logger.LogInformation("[DeferredApplyController] SubmitDeferredApply end, success={Success}", result.IsSuccess);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[DeferredApplyController] 提交缓考申请失败: {Message}", ex.Message);
                return ResultHelper.Error("提交缓考申请失败");
            }
        }

        /// <summary>
        /// 获取学生的缓考申请列表
        /// </summary>
        /// <param name="studentId"></param>
        /// <returns></returns>
        [HttpGet("my-applies/{studentId}")]
        public async Task<ApiResult> GetMyDeferredApplies(string studentId)
        {
            try
            {
                if (string.IsNullOrEmpty(studentId))
                {
                    return ResultHelper.Error("学生ID不能为空");
                }

                _logger.LogInformation("[DeferredApplyController] GetMyDeferredApplies start, studentId={StudentId}", studentId);

                var applies = await _deferredApplyService.GetMyDeferredApplies(studentId);
                
                _logger.LogInformation("[DeferredApplyController] GetMyDeferredApplies done, studentId={StudentId}, resultCount={Count}", 
                    studentId, applies?.Count ?? 0);
                
                return ResultHelper.Success(applies);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[DeferredApplyController] 获取缓考申请列表失败: {Message}", ex.Message);
                return ResultHelper.Error("获取缓考申请列表失败");
            }
        }
    }
}
