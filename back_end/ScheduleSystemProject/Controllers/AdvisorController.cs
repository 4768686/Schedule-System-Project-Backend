using Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model.Dto.Advisor;
using WebAPI.Controllers;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AdvisorController : BaseController
    {
        private readonly IAdvisorService _advisorService;

        public AdvisorController(IAdvisorService advisorService)
        {
            _advisorService = advisorService;
        }

        /// <summary>
        /// 查询导师列表
        /// </summary>
        [HttpGet("list")]
        public async Task<IActionResult> GetAdvisorList([FromQuery] AdvisorQueryReq req)
        {
            try
            {
                var result = await _advisorService.GetAdvisorListAsync(req);
                return Ok(new { success = true, data = result, message = "查询成功" });
            }
            catch (Exception ex)
            {
                return Ok(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// 获取导师详情
        /// </summary>
        [HttpGet("detail/{teacherId}")]
        public async Task<IActionResult> GetAdvisorDetail(string teacherId)
        {
            try
            {
                var result = await _advisorService.GetAdvisorDetailAsync(teacherId);
                if (result == null)
                {
                    return Ok(new { success = false, message = "未找到导师信息" });
                }
                return Ok(new { success = true, data = result, message = "查询成功" });
            }
            catch (Exception ex)
            {
                return Ok(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// 根据专业查询导师
        /// </summary>
        [HttpGet("major/{majorId}")]
        public async Task<IActionResult> GetAdvisorByMajor(string majorId)
        {
            try
            {
                var result = await _advisorService.GetAdvisorByMajorAsync(majorId);
                return Ok(new { success = true, data = result, message = "查询成功" });
            }
            catch (Exception ex)
            {
                return Ok(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// 根据状态查询导师
        /// </summary>
        [HttpGet("status/{status}")]
        public async Task<IActionResult> GetAdvisorByStatus(string status)
        {
            try
            {
                var result = await _advisorService.GetAdvisorByStatusAsync(status);
                return Ok(new { success = true, data = result, message = "查询成功" });
            }
            catch (Exception ex)
            {
                return Ok(new { success = false, message = ex.Message });
            }
        }
    }
}
