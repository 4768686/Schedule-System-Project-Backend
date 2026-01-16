using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace WebAPI.Controllers
{
    [ApiController]
    [Authorize]
    public class BaseController : ControllerBase
    {
        public string userId { get; set; }

        // 在 BaseController.cs 中添加更多调试信息
        // BaseController.cs
        protected string GetCurrentUserId()
        {
            // 优先使用标准Claim类型
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier) ??
                             User.FindFirst(JwtRegisteredClaimNames.Sub);

            if (userIdClaim != null)
            {
                userId = userIdClaim.Value;
                return userId;
            }

            // 调试信息
            Console.WriteLine("无法获取用户ID，当前所有Claims:");
            foreach (var claim in User.Claims)
            {
                Console.WriteLine($"Type: {claim.Type}, Value: {claim.Value}");
            }

            throw new UnauthorizedAccessException("无法获取当前用户ID");
        }


        protected string GetCurrentUserType()
        {
            // 尝试多种可能的 Claim 类型
            var userTypeClaim = User.FindFirst("userType") ??
                               User.FindFirst(ClaimTypes.Role) ??
                               User.FindFirst("role") ??
                               User.FindFirst("type");

            if (userTypeClaim != null)
            {
                return userTypeClaim.Value;
            }

            // 调试信息：输出所有 Claims
            Console.WriteLine("无法获取用户类型，当前所有 Claims:");
            foreach (var claim in User.Claims)
            {
                Console.WriteLine($"Type: {claim.Type}, Value: {claim.Value}");
            }

            throw new UnauthorizedAccessException("无法获取当前用户类型");
        }

        /// <summary>
        /// 验证当前用户是否为指定类型
        /// </summary>
        /// <param name="expectedUserType">期望的用户类型</param>
        /// <returns>是否为指定类型</returns>
        protected bool IsCurrentUserType(string expectedUserType)
        {
            var currentUserType = GetCurrentUserType();
            return string.Equals(currentUserType, expectedUserType, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// 验证当前用户是否为管理员
        /// </summary>
        /// <returns>是否为管理员</returns>
        protected bool IsAdmin()
        {
            return IsCurrentUserType("Admin");
        }

        /// <summary>
        /// 验证当前用户是否为学生
        /// </summary>
        /// <returns>是否为学生</returns>
        protected bool IsStudent()
        {
            return IsCurrentUserType("Student");
        }

        /// <summary>
        /// 验证当前用户是否为教师
        /// </summary>
        /// <returns>是否为教师</returns>
        protected bool IsTeacher()
        {
            return IsCurrentUserType("Teacher");
        }
    }
}