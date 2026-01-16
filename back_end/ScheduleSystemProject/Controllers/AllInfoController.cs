// AllInfoController.cs
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Model.Dto.AllInfo;
using Model.Other;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/allInfo")]
    public class AllInfoController : BaseController
    {
        private readonly IAllInfoService _allInfoService;
        private readonly ILogger<AllInfoController> _logger;

        public AllInfoController(IAllInfoService allInfoService, ILogger<AllInfoController> logger)
        {
            _allInfoService = allInfoService;
            _logger = logger;
        }

        [HttpGet("list")]
        public async Task<IActionResult> GetUserList(
             [FromQuery] string? name,
             [FromQuery] string? majorName,
             [FromQuery] string? gender,
             [FromQuery] string? userTypes, // 改为字符串参数
             [FromQuery] int pageIndex = 1,
             [FromQuery] int pageSize = 10)
        {
            try
            {
                // 解析userTypes参数
                List<int>? userTypeList = null;
                if (!string.IsNullOrEmpty(userTypes))
                {
                    userTypeList = userTypes.Split(',')
                        .Select(s => int.TryParse(s, out int result) ? result : (int?)null)
                        .Where(i => i.HasValue)
                        .Select(i => i.Value)
                        .ToList();
                }

                var (list, total) = await _allInfoService.GetUserList(name, majorName, gender, userTypeList, pageIndex, pageSize);
                return Ok(new { IsSuccess = true, Result = list, Total = total });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取用户列表时发生错误");
                return StatusCode(500, new { IsSuccess = false, Message = "服务器内部错误" });
            }
        }
    }
}