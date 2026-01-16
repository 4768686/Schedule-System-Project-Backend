// 数据库课程设计（后端）/ScheduleSystemProject/back_end/ScheduleSystemProject/Controllers/TeachingHandleController.cs

using Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model.Dto.TeachingHandle;
using Model.Other;



using Microsoft.AspNetCore.Http;

using Model.Dto.Login;
using Model.Dto.User;

using SqlSugar;
using WebAPI.Config;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/teachinghandle")]
    [Authorize] // 需要管理员权限
    public class TeachingHandleController : BaseController
    {
        private readonly ILogger<TeachingHandleController> _logger;
        private readonly ITeachingHandleService _teachingHandleService;

        public TeachingHandleController(ILogger<TeachingHandleController> logger, ITeachingHandleService teachingHandleService)
        {
            _logger = logger;
            _teachingHandleService = teachingHandleService;
        }

        /// <summary>
        /// 获取待处理申请列表（管理员用）
        /// </summary>
        /// <param name="searchReq"></param>
        /// <returns></returns>
        [HttpGet("list")]
        public async Task<ApiResult> GetPendingApplyList([FromQuery] TeachingHandleSearchReq searchReq)
        {
            try
            {
                var applies = await _teachingHandleService.GetPendingApplyList(searchReq);
                return ResultHelper.Success(applies);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取待处理申请列表失败");
                return ResultHelper.Error("获取待处理申请列表失败");
            }
        }

        /// <summary>
        /// 同意申请
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        [HttpPost("approve")]
        public async Task<ApiResult> ApproveApply([FromBody] ApproveTeachingApplyReq req)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return ResultHelper.Error("参数验证失败");
                }

                var result = await _teachingHandleService.ApproveTeachingApply(req);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "同意申请失败");
                return ResultHelper.Error("同意申请失败");
            }
        }

        /// <summary>
        /// 拒绝申请
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        [HttpPost("reject")]
        public async Task<ApiResult> RejectApply([FromBody] RejectTeachingApplyReq req)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return ResultHelper.Error("参数验证失败");
                }

                var result = await _teachingHandleService.RejectTeachingApply(req);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "拒绝申请失败");
                return ResultHelper.Error("拒绝申请失败");
            }
        }

        /// <summary>
        /// 批量同意申请
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        [HttpPost("batchapprove")]
        public async Task<ApiResult> BatchApproveApply([FromBody] BatchProcessTeachingApplyReq req)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return ResultHelper.Error("参数验证失败");
                }

                var result = await _teachingHandleService.BatchApproveTeachingApply(req);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "批量同意申请失败");
                return ResultHelper.Error("批量同意申请失败");
            }
        }

        /// <summary>
        /// 批量拒绝申请
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        [HttpPost("batchreject")]
        public async Task<ApiResult> BatchRejectApply([FromBody] BatchProcessTeachingApplyReq req)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return ResultHelper.Error("参数验证失败");
                }

                var result = await _teachingHandleService.BatchRejectTeachingApply(req);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "批量拒绝申请失败");
                return ResultHelper.Error("批量拒绝申请失败");
            }
        }

        /// <summary>
        /// 删除申请记录
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        [HttpPost("delete")]
        public async Task<ApiResult> DeleteApply([FromBody] DeleteTeachingApplyReq req)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return ResultHelper.Error("参数验证失败");
                }

                var result = await _teachingHandleService.DeleteTeachingApply(req);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "删除申请失败");
                return ResultHelper.Error("删除申请失败");
            }
        }

        /// <summary>
        /// 批量删除申请记录
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        [HttpPost("batchdelete")]
        public async Task<ApiResult> BatchDeleteApply([FromBody] BatchDeleteTeachingApplyReq req)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return ResultHelper.Error("参数验证失败");
                }

                var result = await _teachingHandleService.BatchDeleteTeachingApply(req);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "批量删除申请失败");
                return ResultHelper.Error("批量删除申请失败");
            }
        }
    }
}