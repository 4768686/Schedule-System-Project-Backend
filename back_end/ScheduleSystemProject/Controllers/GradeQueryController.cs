using Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model.Dto.GradeQuery;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class GradeQueryController : BaseController
    {
        private readonly IGradeQueryService _gradeQueryService;

        public GradeQueryController(IGradeQueryService gradeQueryService)
        {
            _gradeQueryService = gradeQueryService;
        }

        /// <summary>
        /// 根据学生ID查询成绩
        /// </summary>
        [HttpGet("student/{studentId}")]
        public async Task<IActionResult> GetGradesByStudent(string studentId)
        {

            Console.WriteLine("开始查询成绩111");
            try
            {
                var result = await _gradeQueryService.GetGradesByStudentAsync(studentId);
                return Ok(new { success = true, data = result, message = "查询成功" });
            }
            catch (Exception ex)
            {
                return Ok(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// 根据条件查询成绩
        /// </summary>
        [HttpGet("search")]
        public async Task<IActionResult> GetGradesByCondition([FromQuery] GradeQueryReq req)
        {
            try
            {
                var result = await _gradeQueryService.GetGradesByConditionAsync(req);
                return Ok(new { success = true, data = result, message = "查询成功" });
            }
            catch (Exception ex)
            {
                return Ok(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// 获取学生成绩汇总
        /// </summary>
        [HttpGet("summary/{studentId}")]
        public async Task<IActionResult> GetGradeSummary(string studentId)
        {
            try
            {
                var result = await _gradeQueryService.GetGradeSummaryAsync(studentId);
                return Ok(new { success = true, data = result, message = "查询成功" });
            }
            catch (Exception ex)
            {
                return Ok(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// 获取学生按学期分组的成绩
        /// </summary>
        [HttpGet("semester/{studentId}")]
        public async Task<IActionResult> GetGradesBySemester(string studentId)
        {
            try
            {
                var result = await _gradeQueryService.GetGradesBySemesterAsync(studentId);
                return Ok(new { success = true, data = result, message = "查询成功" });
            }
            catch (Exception ex)
            {
                return Ok(new { success = false, message = ex.Message });
            }
        }
    }
}
