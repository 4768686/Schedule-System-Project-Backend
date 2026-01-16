using Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Model.Dto.Login;
using Model.Dto.User;
using Model.Other;
using SqlSugar;
using System.IdentityModel.Tokens.Jwt;
using WebAPI.Config;

//需学习一下GET和POST请求的区别
namespace WebAPI.Controllers
{
    [ApiController]    // 标识为API控制器，启用自动模型验证等特性
    [Route("api/user")]
    public class LoginController : BaseController
    {
        private readonly ILogger<LoginController> _logger;
        private readonly IUserService _userService;
        private readonly ICustomJWTService _jwtService;

        public LoginController(ILogger<LoginController> logger, IUserService userService, ICustomJWTService jWTService)
        {
            _logger = logger;
            _userService = userService;
            _jwtService = jWTService;
        }
        [HttpGet]
        [Route("all")]  // 路由为 api/user/all
        public async Task<ActionResult<List<UserRes>>> GetAllUsers()
        {
            var users = await _userService.GetAllUsers();
            return Ok(users);
        }
        [HttpPost("login")]
        public async Task<ApiResult> GetToken([FromBody] LoginReq req)       //async 代表异步方法
        {
            //模型验证
            if (ModelState.IsValid)
            {
                UserRes user = await _userService.GetUser(req);
                if (user == null)
                {
                    return ResultHelper.Error("账号不存在,用户名或密码错误（LoginController 33行）");
                }

                _logger.LogInformation("登录成功，账号密码完全正确");
                _logger.LogInformation(user.ToSqlValue());

                // 获取JWT Token
                var token = await _jwtService.GetToken(user);

                // 调试：输出生成的Token中的Claims
                var handler = new JwtSecurityTokenHandler();
                var jwtToken = handler.ReadJwtToken(token);
                _logger.LogInformation("生成的Token包含Claims:");
                foreach (var claim in jwtToken.Claims)
                {
                    _logger.LogInformation($"Type: {claim.Type}, Value: {claim.Value}");
                }

                // 创建包含Token和UserType的匿名对象
                var result = new
                {
                    Token = token,
                    user.UserType,  // 添加UserType字段
                    user.Id,
                    user.Name,
                    user.NickName
                };

                return ResultHelper.Success(result);
            }
            else
            {
                return ResultHelper.Error("参数传参错误，LoginController 41行");
            }
        }
        [HttpPost("forget")]
        public async Task<IActionResult> ForgetPassWord([FromBody] Forgetreq req)
        {
            try
            {
                // 调用邮件服务发送邮件
                bool isSent = await _userService.ForgetPassword(req);

                if (isSent)
                {
                    return Ok(new { IsSuccess = true, Message = "请查收邮件" });
                }
                else
                {
                    return StatusCode(500, new { message = "邮件发送失败，请稍后重试" });
                }
            }
            catch (System.Exception ex)
            {
                // 记录异常日志
                Console.WriteLine($"发送密码找回邮件时发生错误: {ex.Message}");
                return StatusCode(500, new { message = "服务器内部错误，请联系管理员" });
            }

        }

        [HttpPost("verification")]

        public async Task<IActionResult> GetVerificationCode([FromBody] VerificationReq req)
        {
            bool isSent = await _userService.GetVerification(req);
            if (isSent)
            {

                return StatusCode(200, new { message = "验证码已经发送，请注意查收" });

            }
            else
            {

                return StatusCode(500, new { message = "用户名和邮箱有误，请重新检查" });

            }

        }
        [HttpPost("forgetpassword")]
        public async Task<IActionResult> ForgetPassword([FromBody] Forgetreq req)
        {
            bool isSuccess = await _userService.ForgetPassword(req);
            if (isSuccess)
            {

                return StatusCode(200, new { message = "密码已经更新，请使用新密码重新登录" });

            }
            else
            {

                return StatusCode(500, new { message = "密码更新失败，请检查是否存在信息错误" });

            }

        }

    }
}