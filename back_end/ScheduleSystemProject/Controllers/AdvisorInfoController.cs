using Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model.Dto.AdvisorInfo;
using WebAPI.Controllers;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AdvisorInfoController : BaseController
    {
        private readonly IAdvisorInfoService _advisorInfoService;

        public AdvisorInfoController(IAdvisorInfoService advisorInfoService)
        {
            _advisorInfoService = advisorInfoService;
        }

        /// <summary>
        /// 根据教师ID获取导师信息
        /// </summary>
        [HttpGet("detail/{teacherId}")]
        public async Task<IActionResult> GetAdvisorInfoById(string teacherId)
        {
            try
            {
                var result = await _advisorInfoService.GetAdvisorInfoByIdAsync(teacherId);
                if (result == null)
                {
                    return Ok(new { IsSuccess = false, Message = "未找到导师信息" });
                }
                return Ok(new { IsSuccess = true, Result = result, Message = "查询成功" });
            }
            catch (Exception ex)
            {
                return Ok(new { IsSuccess = false, Message = ex.Message });
            }
        }

        /// <summary>
        /// 更新导师信息
        /// </summary>
        [HttpPut("update/{teacherId}")]
        public async Task<IActionResult> UpdateAdvisorInfo(string teacherId, [FromBody] AdvisorInfoReq req)
        {
            try
            {
                var result = await _advisorInfoService.UpdateAdvisorInfoAsync(teacherId, req);
                if (result)
                {
                    return Ok(new { IsSuccess = true, Message = "更新成功" });
                }
                else
                {
                    return Ok(new { IsSuccess = false, Message = "更新失败，教师不存在" });
                }
            }
            catch (Exception ex)
            {
                return Ok(new { IsSuccess = false, Message = ex.Message });
            }
        }
    }
}
