using Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Model.Dto.Qrcode;
using Model.Entitys;
using Model.Other;
using WebAPI.Config;
using WebAPI.Controllers;
namespace Controller
{
    [ApiController]
    [Route("api/qrcode")]
    public class QrcodeController : ControllerBase
    {
        private readonly IQrcodeService _qrcodeService;
        private readonly ILogger<LoginController> _logger;
        public QrcodeController(ILogger<LoginController> logger, IQrcodeService qrcodeService)
        {
            _qrcodeService = qrcodeService;
            _logger = logger;

        }

        // 获取某课程某次签到的学生列表
        [HttpGet("signin-list")]
        public async Task<IActionResult> GetSignInStudents([FromQuery]SignReq req)
        {

            var students = await _qrcodeService.GetCheckedInStudents(req);
            return Ok(new { IsSuccess = true, Result = students });
        }

        // 学生扫码签到
        [HttpPost("signin")]
        
        public async Task<IActionResult> StudentSignIn([FromBody] Sign sign)
        {

            _logger.LogInformation("开始签到");
            _logger.LogInformation(sign.SignTime.ToString());

            var success = await _qrcodeService.AddCheckedInStudent(sign);
            if (success)
            {
                return Ok(new { IsSuccess = true });
            }
            return Ok(new { IsSuccess = false, Message = "该学生已签到" });
        }

        [HttpGet("class-list")]
        public async Task<IActionResult> GetClassList([FromQuery] string TeacherId)
        {

            _logger.LogInformation("开始查询课程，对应的教师Id为:"+TeacherId);
            

            var classes = await _qrcodeService.GetClassList(TeacherId);
            return Ok(new { IsSuccess = true, Result = classes });
        }
    }
}
