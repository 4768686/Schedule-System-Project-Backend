using Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model.Dto.Classroom;
using WebAPI.Controllers;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ClassroomController : BaseController
    {
        private readonly IClassroomService _classroomService;

        public ClassroomController(IClassroomService classroomService)
        {
            _classroomService = classroomService;
        }

        /// <summary>
        /// 查询教室使用情况
        /// </summary>
        [HttpGet("usage")]
        public async Task<IActionResult> GetClassroomUsage([FromQuery] ClassroomQueryReq req)
        {
            try
            {
                var result = await _classroomService.GetClassroomUsageAsync(req);
                return Ok(new { success = true, data = result, message = "查询成功" });
            }
            catch (Exception ex)
            {
                return Ok(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// 获取校区列表
        /// </summary>
        [HttpGet("campus")]
        public async Task<IActionResult> GetCampusList()
        {
            try
            {
                var result = await _classroomService.GetCampusListAsync();
                return Ok(new { success = true, data = result, message = "查询成功" });
            }
            catch (Exception ex)
            {
                return Ok(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// 根据校区获取教学楼列表
        /// </summary>
        [HttpGet("buildings/{campusId}")]
        public async Task<IActionResult> GetBuildingList(string campusId)
        {
            try
            {
                var result = await _classroomService.GetBuildingListAsync(campusId);
                return Ok(new { success = true, data = result, message = "查询成功" });
            }
            catch (Exception ex)
            {
                return Ok(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// 获取时间段列表
        /// </summary>
        [HttpGet("timeslots")]
        public async Task<IActionResult> GetTimeSlotList()
        {
            try
            {
                var result = await _classroomService.GetTimeSlotListAsync();
                return Ok(new { success = true, data = result, message = "查询成功" });
            }
            catch (Exception ex)
            {
                return Ok(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// 获取教室详细信息
        /// </summary>
        [HttpGet("info/{classroomId}")]
        public async Task<IActionResult> GetClassroomInfo(string classroomId)
        {
            try
            {
                var result = await _classroomService.GetClassroomInfoAsync(classroomId);
                if (result != null)
                {
                    return Ok(new { success = true, data = result, message = "查询成功" });
                }
                return Ok(new { success = false, message = "未找到教室信息" });
            }
            catch (Exception ex)
            {
                return Ok(new { success = false, message = ex.Message });
            }
        }
    }
}
