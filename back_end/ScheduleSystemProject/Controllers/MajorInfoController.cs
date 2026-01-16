// MajorInfoController.cs
using System.Threading.Tasks;
using Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;  // 添加日志命名空间
using Model.Other;
using WebAPI.Config;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/major")]
    public class MajorInfoController : ControllerBase
    {
        private readonly IMajorInfoService _majorService;
        private readonly ILogger<MajorInfoController> _logger;  // 添加日志接口

        public MajorInfoController(
            IMajorInfoService majorService,
            ILogger<MajorInfoController> logger)  // 注入日志服务
        {
            _majorService = majorService;
            _logger = logger;
        }

        [HttpGet("list")]
        public async Task<ApiResult> GetMajorList()
        {
            _logger.LogInformation("开始获取专业列表");
            try
            {
                var list = await _majorService.GetMajorList();
                _logger.LogInformation($"成功获取专业列表，数量：{list?.Count ?? 0}");
                return ResultHelper.Success(list);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取专业列表时发生异常");
                return ResultHelper.Error("服务器内部错误");
            }
        }
    }
}