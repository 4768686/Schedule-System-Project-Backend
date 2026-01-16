using Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration.UserSecrets;
using Microsoft.Extensions.Logging;
using Model.Dto.InformationApply;
using Model.Other;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using WebAPI.Config;
using WebAPI.Controllers;
using Oracle.ManagedDataAccess.Client; // 添加Oracle异常处理

namespace ScheduleSystemProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class InformationApplyController : BaseController
    {
        private readonly IInformationApplyService _infoApplyService;
        private readonly ILogger<InformationApplyController> _logger;

        public InformationApplyController(
            IInformationApplyService infoApplyService,
            ILogger<InformationApplyController> logger)
        {
            _infoApplyService = infoApplyService;
            _logger = logger;
        }

        /// <summary>
        /// 提交消息申请
        /// </summary>
        [HttpPost("submit")]
        public async Task<ApiResult> SubmitApply([FromBody] InformationApplyReq req)
        {
            var currentUserId = GetCurrentUserId();

            try
            {
                if (string.IsNullOrEmpty(currentUserId))
                {
                    _logger.LogError("1无法从Token中获取用户ID");
                    return ResultHelper.Error("无法获取当前用户ID");
                }

                if (!ModelState.IsValid)
                {
                    return ResultHelper.Error("参数验证失败");
                }

                _logger.LogInformation("用户 {userId} 正在提交消息申请", currentUserId);
                return await _infoApplyService.SubmitInformationApply(req, currentUserId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "用户 {userId} 提交消息申请失败", currentUserId);
                return ResultHelper.Error("提交消息申请失败");
            }
        }

        /// <summary>
        /// 获取当前用户的消息申请列表
        /// </summary>
        [HttpGet("list")]
        public async Task<ApiResult> GetApplyList()
        {
            var currentUserId = GetCurrentUserId();

            try
            {
                if (string.IsNullOrEmpty(currentUserId))
                {
                    _logger.LogError("2无法从Token中获取用户ID");
                    return ResultHelper.Error("无法获取当前用户ID");
                }

                _logger.LogInformation("用户 {userId} 正在获取申请列表", currentUserId);
                var applies = await _infoApplyService.GetInformationApplyList(currentUserId);
                return ResultHelper.Success(applies);
            }
            catch (OracleException oraEx) // 专门处理Oracle异常
            {
                _logger.LogError(oraEx, "用户 {userId} 获取消息申请列表时数据库错误", currentUserId);

                // 检查是否是列名错误
                if (oraEx.Message.Contains("FINAL_DESICION"))
                {
                    return ResultHelper.Error("系统配置错误，请联系管理员修复数据库字段");
                }

                return ResultHelper.Error("数据库操作失败，请稍后重试");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "用户 {userId} 获取消息申请列表失败", currentUserId);
                return ResultHelper.Error("获取消息申请列表失败");
            }
        }

        /// <summary>
        /// 撤回消息申请
        /// </summary>
        [HttpPost("withdraw/{infoApplyId}")]
        public async Task<ApiResult> WithdrawApply(string infoApplyId)
        {
            var currentUserId = GetCurrentUserId();

            try
            {
                if (string.IsNullOrEmpty(currentUserId))
                {
                    _logger.LogError("3无法从Token中获取用户ID");
                    return ResultHelper.Error("无法获取当前用户ID");
                }

                if (string.IsNullOrEmpty(infoApplyId))
                {
                    return ResultHelper.Error("申请ID不能为空");
                }

                _logger.LogInformation("用户 {userId} 正在撤回申请 {applyId}", currentUserId, infoApplyId);
                return await _infoApplyService.WithdrawInformationApply(infoApplyId, currentUserId);
            }
            catch (OracleException oraEx) // 处理Oracle异常
            {
                _logger.LogError(oraEx, "用户 {userId} 撤回申请 {applyId} 时数据库错误",
                    currentUserId, infoApplyId);

                return ResultHelper.Error("数据库操作失败，请稍后重试");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "用户 {userId} 撤回申请 {applyId} 失败",
                    currentUserId, infoApplyId);
                return ResultHelper.Error("撤回消息申请失败");
            }
        }

        [HttpPost("batchDelete")]
        public async Task<ApiResult> BatchDeleteApply([FromBody] List<string> infoApplyIds)
        {
            var currentUserId = GetCurrentUserId();

            try
            {
                if (string.IsNullOrEmpty(currentUserId))
                {
                    _logger.LogError("4无法从Token中获取用户ID");
                    return ResultHelper.Error("无法获取当前用户ID");
                }

                if (infoApplyIds == null || infoApplyIds.Count == 0)
                {
                    return ResultHelper.Error("申请ID列表不能为空");
                }

                _logger.LogInformation("用户 {userId} 正在批量删除申请，数量: {count}", currentUserId, infoApplyIds.Count);
                return await _infoApplyService.BatchDeleteInformationApply(infoApplyIds, currentUserId);
            }
            catch (OracleException oraEx) // 处理Oracle异常
            {
                _logger.LogError(oraEx, "用户 {userId} 批量删除申请时数据库错误", currentUserId);
                return ResultHelper.Error("数据库操作失败，请稍后重试");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "用户 {userId} 批量删除申请失败", currentUserId);
                return ResultHelper.Error("批量删除申请失败");
            }
        }

        private string GetCurrentUserId()
        {
            try
            {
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
                    return userId;
                }

                // 3. 尝试直接从Authorization头解析Token
                userId = TryGetUserIdFromToken();

                if (!string.IsNullOrEmpty(userId))
                {
                    return userId;
                }

                // 4. 记录所有可用声明用于调试
                LogAllClaimsForDebugging();

                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取用户ID时发生异常");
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
                    _logger.LogInformation("通过声明类型 '{claimType}' 获取用户ID: {userId}",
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
                        _logger.LogInformation("通过Token声明 '{claimType}' 获取用户ID: {userId}",
                            claimType, claim.Value);
                        return claim.Value.Trim(); // 确保去除空格
                    }
                }

                // 尝试从Subject声明获取
                if (!string.IsNullOrEmpty(jwtToken.Subject))
                {
                    _logger.LogInformation("通过Token主题(Subject)获取用户ID: {userId}", jwtToken.Subject);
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