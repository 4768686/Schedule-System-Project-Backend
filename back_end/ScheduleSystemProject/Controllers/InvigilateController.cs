using Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Model.Dto.Invigilate;
using System.Threading.Tasks;

namespace Controller
{
    // 监考相关功能
    [ApiController]
    [Route("api/invigilate")]
    public class InvigilateController : ControllerBase
    {
        private readonly IInvigilateService _invigilateService;
        private readonly ILogger<InvigilateController> _logger;

        public InvigilateController(ILogger<InvigilateController> logger, IInvigilateService invigilateService)
        {
            _logger = logger;
            _invigilateService = invigilateService;
        }

        // 获取指定教师的监考列表
        [HttpGet("list")]
        public async Task<IActionResult> GetInvigilateList([FromQuery] string teacherId)
        {
            _logger.LogInformation("开始查询教师 {TeacherId} 的监考列表", teacherId);
            var result = await _invigilateService.GetInvigilateList(teacherId);
            return Ok(new { IsSuccess = true, Result = result });
        }

        // 随机安排座位
        [HttpPost("arrange-seats")]
        public async Task<IActionResult> ArrangeSeats([FromBody] SeatArrangementRequest req)
        {
            if (req == null)
            {
                return BadRequest(new { IsSuccess = false, Message = "请求参数不能为空" });
            }
            _logger.LogInformation("收到排座请求");
            var result = await _invigilateService.GenerateSeatArrangement(req);
            return Ok(new { IsSuccess = true, Result = result });
        }
    }
}