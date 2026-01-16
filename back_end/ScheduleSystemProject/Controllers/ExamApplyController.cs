using Interface;
using Microsoft.AspNetCore.Mvc;
using Model.Dto.ExamApply;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/exam-apply")]
    public class ExamApplyController : BaseController
    {
        private readonly IExamApplyService _examApplyService;

        public ExamApplyController(IExamApplyService examApplyService)
        {
            _examApplyService = examApplyService;
        }

        [HttpGet("list")]// 获取教师的考试申请列表
        public async Task<IActionResult> GetList([FromQuery] string teacherId)
        {
            var list = await _examApplyService.GetApplyListByTeacher(teacherId);
            return Ok(new { IsSuccess = true, Result = list });
        }

        [HttpGet("my-courses")]// 获取教师所教的课程和班级列表
        public async Task<IActionResult> GetMyCourses([FromQuery] string teacherId)
        {
            var courses = await _examApplyService.GetCoursesByTeacher(teacherId);
            return Ok(new { IsSuccess = true, Result = courses });
        }

        [HttpPost("create")]// 创建考试申请
        public async Task<IActionResult> Create([FromForm] ExamApplyCreateReq req)
        {
            var teacherId = HttpContext.Request.Form["teacherId"].FirstOrDefault();
            if (string.IsNullOrEmpty(teacherId))
            {
                return BadRequest(new { IsSuccess = false, Message = "无法获取用户信息" });
            }

            var success = await _examApplyService.CreateApply(req, teacherId);
            if (success)
            {
                return Ok(new { IsSuccess = true, Message = "申请提交成功" });
            }
            return BadRequest(new { IsSuccess = false, Message = "申请提交失败" });
        }

        [HttpGet("buildings")]// 获取所有教学楼列表
        public async Task<IActionResult> GetBuildings()
        {
            var buildings = await _examApplyService.GetBuildings();
            return Ok(new { IsSuccess = true, Result = buildings });
        }

        [HttpGet("available-classrooms")]// 获取指定时间段内可用的教室列表
        public async Task<IActionResult> GetAvailableClassrooms([FromQuery] DateTime startTime, [FromQuery] int duration, [FromQuery] string buildingId)
        {
            if (startTime == DateTime.MinValue || duration <= 0 || string.IsNullOrEmpty(buildingId))
            {
                return BadRequest(new { IsSuccess = false, Message = "缺少必要的查询参数" });
            }
            var classrooms = await _examApplyService.GetAvailableClassrooms(startTime, duration, buildingId);
            return Ok(new { IsSuccess = true, Result = classrooms });
        }

        [HttpGet("download-paper/{applyId}")]// 下载考试申请的试卷文件
        public async Task<IActionResult> DownloadPaper(string applyId)
        {
            var (fileContents, fileName) = await _examApplyService.DownloadPaper(applyId);

            if (fileContents == null || fileContents.Length == 0)
            {
                return NotFound("未找到文件或文件为空");
            }

            return File(fileContents, "application/octet-stream", fileName);// 返回一个文件流，浏览器会自动触发下载
        }

        [HttpPost("cancel/{applyId}")]// 取消考试申请
        public async Task<IActionResult> Cancel(string applyId)
        {
            var success = await _examApplyService.CancelApply(applyId);
            if (success)
            {
                return Ok(new { IsSuccess = true, Message = "申请已成功取消" });
            }
            return BadRequest(new { IsSuccess = false, Message = "取消申请失败" });
        }
    }
}