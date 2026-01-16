// YearSemesterStartController.cs
using Microsoft.AspNetCore.Mvc;
using Model.Other;
using Service;
using System;
using System.Threading.Tasks;

namespace ScheduleSystemProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class YearSemesterStartController : ControllerBase
    {
        private readonly IYearSemesterStartService _yearSemesterStartService;

        public YearSemesterStartController(IYearSemesterStartService yearSemesterStartService)
        {
            _yearSemesterStartService = yearSemesterStartService;
        }

        [HttpGet("start-date")]
        public async Task<ApiResult> GetSemesterStartDate([FromQuery] string year, [FromQuery] string semester)
        {
            try
            {
                var startDate = await _yearSemesterStartService.GetSemesterStartDate(year, semester);
                return startDate == null ? ResultHelper.Error("未找到对应的学期开学日期") : ResultHelper.Success(new { startDate });
            }
            catch (Exception ex)
            {
                return ResultHelper.Error($"获取学期开学日期失败: {ex.Message}");
            }
        }

        [HttpGet("current")]
        public async Task<ApiResult> GetCurrentSemesterInfo()
        {
            try
            {
                var currentDate = DateTime.Now;
                var semesterInfo = await _yearSemesterStartService.GetCurrentSemesterInfo(currentDate);
                if (semesterInfo == null)
                {
                    return ResultHelper.Error("未找到当前学期信息");
                }
                return ResultHelper.Success(semesterInfo);
            }
            catch (Exception ex)
            {
                return ResultHelper.Error($"获取当前学期信息失败: {ex.Message}");
            }
        }

        [HttpGet("current-week")]
        public async Task<ApiResult> GetCurrentWeek([FromQuery] string year, [FromQuery] string semester)
        {
            try
            {
                var currentDate = DateTime.Now;
                var currentWeek = await _yearSemesterStartService.CalculateCurrentWeek(currentDate, year, semester);
                return ResultHelper.Success(new { currentWeek });
            }
            catch (Exception ex)
            {
                return ResultHelper.Error($"计算当前周失败: {ex.Message}");
            }
        }
    }
}