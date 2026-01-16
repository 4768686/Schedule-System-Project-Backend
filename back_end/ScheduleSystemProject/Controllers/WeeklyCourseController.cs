using Microsoft.AspNetCore.Mvc;
using Interface;
using Model.Dto.WeeklyCourse;
using Model.Other;
using System.Threading.Tasks;

namespace ScheduleSystemProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WeeklyCourseController : ControllerBase
    {
        private readonly IWeeklyCourseService _weeklyCourseService;

        public WeeklyCourseController(IWeeklyCourseService weeklyCourseService)
        {
            _weeklyCourseService = weeklyCourseService;
        }

        /// <summary>
        /// 获取周课表（通用）
        /// </summary>
        [HttpGet("schedule")]
        public async Task<ApiResult> GetWeeklySchedule([FromQuery] WeeklyScheduleSearchParams searchParams)
        {
            try
            {
                return await _weeklyCourseService.GetWeeklyScheduleAsync(searchParams);
            }
            catch (Exception ex)
            {
                return ResultHelper.Error($"获取周课表失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 获取学生课表
        /// </summary>
        [HttpGet("student")]
        public async Task<ApiResult> GetStudentSchedule([FromQuery] WeeklyScheduleSearchParams searchParams)
        {
            try
            {
                searchParams.userType = "3";
                return await _weeklyCourseService.GetStudentScheduleAsync(searchParams);
            }
            catch (Exception ex)
            {
                return ResultHelper.Error($"获取学生课表失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 获取教师课表
        /// </summary>
        [HttpGet("teacher")]
        public async Task<ApiResult> GetTeacherSchedule([FromQuery] WeeklyScheduleSearchParams searchParams)
        {
            try
            {
                searchParams.userType = "2";
                return await _weeklyCourseService.GetTeacherScheduleAsync(searchParams);
            }
            catch (Exception ex)
            {
                return ResultHelper.Error($"获取教师课表失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 获取管理员课表
        /// </summary>
        [HttpGet("admin")]
        public async Task<ApiResult> GetAdminWeeklySchedule([FromQuery] WeeklyScheduleSearchParams searchParams)
        {
            try
            {
                searchParams.userType = "0";
                return await _weeklyCourseService.GetAdminWeeklyScheduleAsync(searchParams);
            }
            catch (Exception ex)
            {
                return ResultHelper.Error($"获取管理员课表失败: {ex.Message}");
            }
        }
    }
}