using Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Model.Other;
using System;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using WebAPI.Config;
using WebAPI.Controllers;

namespace ScheduleSystemProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class MyInformationController : BaseController
    {
        private readonly IMyInformationService _myInformationService;
        private readonly ILogger<MyInformationController> _logger;

        public MyInformationController(
            IMyInformationService myInformationService,
            ILogger<MyInformationController> logger)
        {
            _myInformationService = myInformationService;
            _logger = logger;
        }

        /// <summary>
        /// 获取当前用户的信息通知
        /// </summary>
        /// <param name="types">信息类型(多个用逗号分隔)</param>
        /// <param name="startTime">筛选起始时间(yyyy-MM-dd)</param>
        /// <param name="page">页码(默认1)</param>
        /// <param name="pageSize">每页数量(默认10)</param>
        [HttpGet]
        public async Task<ApiResult> GetMyInformations(
     string? types = null,
     string? startTime = null,
     [Range(1, int.MaxValue, ErrorMessage = "页码必须大于0")] int page = 1,
     [Range(1, 100, ErrorMessage = "每页数量必须在1-100之间")] int pageSize = 10)
        {
            try
            {
                _logger.LogInformation("获取用户通知: 类型={TypeFilter} 时间={TimeFilter} 页码={Page} 每页={PageSize}",
                    string.IsNullOrEmpty(types) ? "ALL" : types,
                    string.IsNullOrEmpty(startTime) ? "ALL" : startTime,
                    page, pageSize);

                // 优化日期验证 ========================
                DateTime? filterDate = null;
                if (!string.IsNullOrWhiteSpace(startTime))
                {
                    // 使用精确格式验证
                    if (DateTime.TryParseExact(
                        startTime,
                        "yyyy-MM-dd",
                        System.Globalization.CultureInfo.InvariantCulture,
                        System.Globalization.DateTimeStyles.None,
                        out var parsedDate))
                    {
                        filterDate = parsedDate;
                    }
                    else
                    {
                        return ResultHelper.Error("起始时间格式无效，请使用 yyyy-MM-dd 格式");
                    }
                }
                // =====================================

                // 调用服务层获取数据
                var result = await _myInformationService.GetMyInformations(
                    types,
                    filterDate,
                    page,
                    pageSize);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取用户通知失败: {Message}", ex.Message);
                return ResultHelper.Error("获取通知信息失败，请稍后重试");
            }
        }
    }
}