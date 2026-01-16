using Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model.Dto.AdvisorApply;
using WebAPI.Controllers;

namespace WebAPI.Controllers
{
    /// <summary>
    /// 撤回申请请求参数
    /// </summary>
    public class WithdrawRequest
    {
        public string Id { get; set; } = string.Empty;
    }

    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AdvisorApplyController : BaseController
    {
        private readonly IAdvisorApplyService _advisorApplyService;

        public AdvisorApplyController(IAdvisorApplyService advisorApplyService)
        {
            _advisorApplyService = advisorApplyService;
        }

        /// <summary>
        /// 获取导师申请列表
        /// </summary>
        [HttpGet("list")]
        public async Task<IActionResult> GetAdvisorApplyList([FromQuery] AdvisorApplyQueryReq req)
        {
            try
            {
                var result = await _advisorApplyService.GetAdvisorApplyListAsync(req);
                return Ok(new { 
                    IsSuccess = true, 
                    Result = result, 
                    Message = "查询成功" 
                });
            }
            catch (Exception ex)
            {
                return Ok(new { 
                    IsSuccess = false, 
                    Message = ex.Message 
                });
            }
        }

        /// <summary>
        /// 提交导师申请
        /// </summary>
        [HttpPost("submit")]
        public async Task<IActionResult> SubmitAdvisorApply([FromBody] AdvisorApplySubmitReq req)
        {
            try
            {
                if (string.IsNullOrEmpty(req.TeacherId))
                {
                    return Ok(new { 
                        IsSuccess = false, 
                        Message = "教师ID不能为空" 
                    });
                }

                if (string.IsNullOrEmpty(req.Information))
                {
                    return Ok(new { 
                        IsSuccess = false, 
                        Message = "申请原因不能为空" 
                    });
                }

                var result = await _advisorApplyService.SubmitAdvisorApplyAsync(req);
                if (result)
                {
                    return Ok(new { 
                        IsSuccess = true, 
                        Message = "申请提交成功" 
                    });
                }
                else
                {
                    return Ok(new { 
                        IsSuccess = false, 
                        Message = "申请提交失败" 
                    });
                }
            }
            catch (Exception ex)
            {
                return Ok(new { 
                    IsSuccess = false, 
                    Message = ex.Message 
                });
            }
        }

        /// <summary>
        /// 撤回导师申请
        /// </summary>
        [HttpPost("withdraw")]
        public async Task<IActionResult> WithdrawAdvisorApply([FromBody] WithdrawRequest request)
        {
            try
            {
                if (string.IsNullOrEmpty(request.Id))
                {
                    return Ok(new { 
                        IsSuccess = false, 
                        Message = "申请ID不能为空" 
                    });
                }

                var result = await _advisorApplyService.WithdrawAdvisorApplyAsync(request.Id);
                if (result)
                {
                    return Ok(new { 
                        IsSuccess = true, 
                        Message = "申请撤回成功" 
                    });
                }
                else
                {
                    return Ok(new { 
                        IsSuccess = false, 
                        Message = "申请撤回失败" 
                    });
                }
            }
            catch (Exception ex)
            {
                return Ok(new { 
                    IsSuccess = false, 
                    Message = ex.Message 
                });
            }
        }

        /// <summary>
        /// 审核导师申请
        /// </summary>
        [HttpPost("review")]
        public async Task<IActionResult> ReviewAdvisorApply([FromBody] AdvisorApplyReviewReq req)
        {
            try
            {
                if (string.IsNullOrEmpty(req.ApplyId))
                {
                    return Ok(new { 
                        IsSuccess = false, 
                        Message = "申请ID不能为空" 
                    });
                }

                if (string.IsNullOrEmpty(req.FinalDecision))
                {
                    return Ok(new { 
                        IsSuccess = false, 
                        Message = "审核结果不能为空" 
                    });
                }

                if (req.FinalDecision != "Y" && req.FinalDecision != "N")
                {
                    return Ok(new { 
                        IsSuccess = false, 
                        Message = "审核结果只能是Y(同意)或N(拒绝)" 
                    });
                }

                var result = await _advisorApplyService.ReviewAdvisorApplyAsync(req);
                if (result)
                {
                    return Ok(new { 
                        IsSuccess = true, 
                        Message = "审核完成" 
                    });
                }
                else
                {
                    return Ok(new { 
                        IsSuccess = false, 
                        Message = "审核失败" 
                    });
                }
            }
            catch (Exception ex)
            {
                return Ok(new { 
                    IsSuccess = false, 
                    Message = ex.Message 
                });
            }
        }
    }
}
