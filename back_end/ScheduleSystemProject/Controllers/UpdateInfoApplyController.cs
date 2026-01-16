using Microsoft.AspNetCore.Mvc;
using Interface;
using Model.Dto.UpdateInformationApply;
using Model.Other;
using WebAPI.Controllers;

namespace ScheduleSystemProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UpdateInfoApplyController : BaseController
    {
        private readonly IUpdateInfoApplyService _updateInfoApplyService;

        public UpdateInfoApplyController(IUpdateInfoApplyService updateInfoApplyService)
        {
            _updateInfoApplyService = updateInfoApplyService;
        }

        /// <summary>
        /// 获取更新信息申请列表
        /// </summary>
        /// <param name="applicantId">申请人ID</param>
        /// <param name="applicantType">申请人类型</param>
        /// <param name="finalDecision">审核状态</param>
        /// <param name="applyTimeStart">申请时间开始</param>
        /// <param name="applyTimeEnd">申请时间结束</param>
        /// <returns>申请列表</returns>
        [HttpGet("list")]
        public async Task<ApiResult> GetUpdateInfoApplyList(
            [FromQuery] string? applicantId,
            [FromQuery] string? applicantType,
            [FromQuery] string? finalDecision,
            [FromQuery] DateTime? applyTimeStart,
            [FromQuery] DateTime? applyTimeEnd)
        {
            Console.WriteLine($"=== 控制器接收到头像审批列表请求 ===");
            Console.WriteLine($"请求参数: applicantId={applicantId}, applicantType={applicantType}, finalDecision={finalDecision}");
            
            var searchParams = new UpdateInfoApplySearchParams
            {
                ApplicantId = applicantId,
                ApplicantType = applicantType,
                FinalDecision = finalDecision,
                ApplyTimeStart = applyTimeStart,
                ApplyTimeEnd = applyTimeEnd
            };

            var result = await _updateInfoApplyService.GetUpdateInfoApplyListAsync(searchParams);
            Console.WriteLine($"控制器返回结果: IsSuccess={result.IsSuccess}, Message={result.Msg}");
            return result;
        }

        /// <summary>
        /// 获取更新信息申请详情
        /// </summary>
        /// <param name="applyId">申请ID</param>
        /// <returns>申请详情</returns>
        [HttpGet("detail/{applyId}")]
        public async Task<ApiResult> GetUpdateInfoApplyDetail(string applyId)
        {
            return await _updateInfoApplyService.GetUpdateInfoApplyDetailAsync(applyId);
        }

        /// <summary>
        /// 创建头像审批申请
        /// </summary>
        /// <param name="createParams">创建参数</param>
        /// <returns>操作结果</returns>
        [HttpPost("createPhoto")]
        public async Task<ApiResult> CreatePhotoApply([FromBody] CreatePhotoApplyParams createParams)
        {
            return await _updateInfoApplyService.CreatePhotoApplyAsync(createParams);
        }

        /// <summary>
        /// 审核更新信息申请
        /// </summary>
        /// <param name="reviewParams">审核参数</param>
        /// <returns>操作结果</returns>
        [HttpPost("review")]
        public async Task<ApiResult> ReviewUpdateInfoApply([FromBody] ReviewUpdateInfoApplyParams reviewParams)
        {
            return await _updateInfoApplyService.ReviewUpdateInfoApplyAsync(reviewParams);
        }

        /// <summary>
        /// 批量审核更新信息申请
        /// </summary>
        /// <param name="batchReviewParams">批量审核参数</param>
        /// <returns>操作结果</returns>
        [HttpPost("batchReview")]
        public async Task<ApiResult> BatchReviewUpdateInfoApply([FromBody] BatchReviewUpdateInfoApplyParams batchReviewParams)
        {
            return await _updateInfoApplyService.BatchReviewUpdateInfoApplyAsync(batchReviewParams);
        }

        /// <summary>
        /// 删除更新信息申请
        /// </summary>
        /// <param name="applyId">申请ID</param>
        /// <returns>操作结果</returns>
        [HttpDelete("delete/{applyId}")]
        public async Task<ApiResult> DeleteUpdateInfoApply(string applyId)
        {
            return await _updateInfoApplyService.DeleteUpdateInfoApplyAsync(applyId);
        }

        /// <summary>
        /// 批量删除更新信息申请
        /// </summary>
        /// <param name="applyIds">申请ID列表</param>
        /// <returns>操作结果</returns>
        [HttpPost("batchDelete")]
        public async Task<ApiResult> BatchDeleteUpdateInfoApply([FromBody] List<string> applyIds)
        {
            return await _updateInfoApplyService.BatchDeleteUpdateInfoApplyAsync(applyIds);
        }

        /// <summary>
        /// 获取待审核的申请数量（用于首页统计等）
        /// </summary>
        /// <returns>待审核数量</returns>
        [HttpGet("pendingCount")]
        public async Task<ApiResult> GetPendingCount()
        {
            var searchParams = new UpdateInfoApplySearchParams
            {
                FinalDecision = "P" // 只查询处理中的申请
            };

            var result = await _updateInfoApplyService.GetUpdateInfoApplyListAsync(searchParams);
            
            if (result.IsSuccess && result.Result is List<UpdateInfoApplyItem> list)
            {
                return ResultHelper.Success(new { PendingCount = list.Count });
            }
            
            return ResultHelper.Success(new { PendingCount = 0 });
        }
    }
}