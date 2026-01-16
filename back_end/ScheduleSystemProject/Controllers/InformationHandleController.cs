using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Reflection.Metadata;
using System.Security.Claims;
using System.Threading.Tasks;
using Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Model.Dto.InformationApply;
using Model.Other;
using WebAPI.Config;
using WebAPI.Controllers;
using Oracle.ManagedDataAccess.Client;
using System.Linq;

namespace ScheduleSystemProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // 需要审核员角色
    public class InformationHandleController : BaseController
    {
        private readonly IInformationHandleService _reviewService;
        private readonly ILogger<InformationHandleController> _logger;

        public InformationHandleController(
            IInformationHandleService reviewService,
            ILogger<InformationHandleController> logger)
        {
            _reviewService = reviewService;
            _logger = logger;
        }

        /// <summary>
        /// 获取待审核列表
        /// </summary>
        [HttpGet("pending")]
        public async Task<ApiResult> GetPendingList()
        {
            try
            {
                var userId = GetCurrentUserId();
                _logger.LogInformation("审核员 {UserId} 获取待审核列表", userId);
                var list = await _reviewService.GetPendingApplications();
                _logger.LogDebug("获取到 {Count} 条待审核记录", list.Count);
                return ResultHelper.Success(list);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "1获取待审核列表失败: {Message}\nStackTrace: {StackTrace}",
                    ex.Message, ex.StackTrace);
                return ResultHelper.Error("2获取待审核列表失败");
            }
        }

        /// <summary>
        /// 审核申请
        /// </summary>
        [HttpPost("review")]
        public async Task<ApiResult> ReviewApplication([FromBody] InformationHandleReq req)
        {
            try
            {
                var reviewerId = GetCurrentUserId();
                if (string.IsNullOrEmpty(reviewerId))
                {
                    _logger.LogWarning("无法获取审核员ID");
                    return ResultHelper.Error("无法获取审核员ID");
                }

                _logger.LogInformation("审核请求: 审核员={ReviewerId}, 申请ID={ApplyId}, 决定={Decision}",
                    reviewerId, req.InfoApplyId, req.FinalDecision);

                return await _reviewService.ReviewApplication(req, reviewerId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "审核申请失败: {Message}\nStackTrace: {StackTrace}",
                    ex.Message, ex.StackTrace);
                return ResultHelper.Error("审核申请失败");
            }
        }

        /// <summary>
        /// 批量删除已审核记录
        /// </summary>
        [HttpPost("bulk-delete")]
        public async Task<ApiResult> BulkDelete([FromBody] List<string> applyIds)
        {
            try
            {
                var userId = GetCurrentUserId();
                if (applyIds == null || applyIds.Count == 0)
                {
                    _logger.LogWarning("审核员 {UserId} 尝试空批量删除", userId);
                    return ResultHelper.Error("请选择要删除的记录");
                }

                _logger.LogInformation("审核员 {UserId} 批量删除 {Count} 条记录", userId, applyIds.Count);
                return await _reviewService.BulkDeleteReviewedApplications(applyIds);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "批量删除失败: {Message}\nStackTrace: {StackTrace}",
                    ex.Message, ex.StackTrace);
                return ResultHelper.Error("批量删除失败");
            }
        }

        private string GetCurrentUserId()
        {
            try
            {
                _logger.LogDebug("开始获取当前用户ID");

                // 1. 检查HttpContext是否可用
                if (HttpContext?.User == null)
                {
                    _logger.LogWarning("HttpContext.User对象为空，无法获取用户ID");
                    return null;
                }

                // 2. 尝试获取所有可能的声明类型（兼容大小写）
                var userId = TryGetUserIdFromClaims();

                if (!string.IsNullOrEmpty(userId))
                {
                    _logger.LogDebug("成功获取用户ID: {UserId}", userId);
                    return userId;
                }

                // 3. 尝试直接从Authorization头解析Token
                userId = TryGetUserIdFromToken();

                if (!string.IsNullOrEmpty(userId))
                {
                    _logger.LogDebug("从Token获取用户ID: {UserId}", userId);
                    return userId;
                }

                // 4. 记录所有可用声明用于调试
                LogAllClaimsForDebugging();

                _logger.LogWarning("所有获取用户ID的方法均失败");
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "获取用户ID时发生异常: {Message}\nStackTrace: {StackTrace}",
                    ex.Message, ex.StackTrace);
                return null;
            }
        }

        private string TryGetUserIdFromClaims()
        {
            // 定义所有可能的声明类型（兼容大小写）
            var possibleClaimTypes = new List<string>
            {
                // 标准声明
                ClaimTypes.NameIdentifier,
                JwtRegisteredClaimNames.Sub,
                
                // 常见自定义声明
                "ID", "Id", "id", "userid", "user_id", "UserId",
                "uid", "Uid", "sub", "Sub", "name", "Name", "preferred_username"
            };

            // 尝试按顺序查找声明
            foreach (var claimType in possibleClaimTypes)
            {
                var claim = HttpContext.User.FindFirst(c =>
                    c.Type.Equals(claimType, StringComparison.OrdinalIgnoreCase));

                if (claim != null && !string.IsNullOrWhiteSpace(claim.Value))
                {
                    _logger.LogInformation("通过声明类型 '{ClaimType}' 获取用户ID: {UserId}",
                        claimType, claim.Value);
                    return claim.Value.Trim(); // 确保去除空格
                }
            }

            return null;
        }

        private string TryGetUserIdFromToken()
        {
            try
            {
                var authHeader = HttpContext.Request.Headers["Authorization"];
                if (string.IsNullOrEmpty(authHeader))
                {
                    _logger.LogWarning("Authorization头为空");
                    return null;
                }

                var token = authHeader.ToString().Replace("Bearer ", "");
                if (string.IsNullOrWhiteSpace(token))
                {
                    _logger.LogWarning("Bearer Token为空");
                    return null;
                }

                var handler = new JwtSecurityTokenHandler();
                var jwtToken = handler.ReadJwtToken(token);

                // 定义所有可能的声明类型（兼容大小写）
                var possibleClaimTypes = new List<string>
                {
                    "ID", "Id", "id", "userid", "user_id", "UserId",
                    "uid", "Uid", "sub", "Sub", "name", "Name", "preferred_username"
                };

                // 在Token声明中查找
                foreach (var claimType in possibleClaimTypes)
                {
                    var claim = jwtToken.Claims.FirstOrDefault(c =>
                        c.Type.Equals(claimType, StringComparison.OrdinalIgnoreCase));

                    if (claim != null && !string.IsNullOrWhiteSpace(claim.Value))
                    {
                        _logger.LogInformation("通过Token声明 '{ClaimType}' 获取用户ID: {UserId}",
                            claimType, claim.Value);
                        return claim.Value.Trim(); // 确保去除空格
                    }
                }

                // 尝试从Subject声明获取
                if (!string.IsNullOrEmpty(jwtToken.Subject))
                {
                    _logger.LogInformation("通过Token主题(Subject)获取用户ID: {UserId}", jwtToken.Subject);
                    return jwtToken.Subject.Trim(); // 确保去除空格
                }

                _logger.LogWarning("无法从Token中找到用户ID声明");
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "解析Token时发生异常");
                return null;
            }
        }

        private void LogAllClaimsForDebugging()
        {
            try
            {
                // 记录User.Claims中的声明
                _logger.LogWarning("User.Claims中的声明列表:");
                foreach (var claim in HttpContext.User.Claims)
                {
                    _logger.LogWarning($"类型: {claim.Type}, 值: {claim.Value}");
                }

                // 尝试记录原始Token中的声明
                try
                {
                    var authHeader = HttpContext.Request.Headers["Authorization"];
                    if (!string.IsNullOrEmpty(authHeader))
                    {
                        var token = authHeader.ToString().Replace("Bearer ", "");
                        if (!string.IsNullOrWhiteSpace(token))
                        {
                            var handler = new JwtSecurityTokenHandler();
                            var jwtToken = handler.ReadJwtToken(token);

                            _logger.LogWarning("原始Token中的声明列表:");
                            foreach (var claim in jwtToken.Claims)
                            {
                                _logger.LogWarning($"类型: {claim.Type}, 值: {claim.Value}");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "记录原始Token声明时出错");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "记录声明信息时出错");
            }
        }
    }
}