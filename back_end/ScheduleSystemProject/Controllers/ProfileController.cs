using Microsoft.AspNetCore.Mvc;
using Model.Dto.Profile;
using Model.Entitys;
using Model.Other;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Config;
using Interface;
using Service;

namespace WebAPI.Controllers
{
    [Route("api/Profile")]
    [ApiController]
    public class ProfileController : BaseController
    {
        private readonly IProfileService _profileService;

        public ProfileController(IProfileService profileService)
        {
            _profileService = profileService;
        }

        // 调整为与myexam功能一致的参数接收方式
        [HttpGet("get-profile")]
        public async Task<ApiResult> GetProfile(string userId, string userType)
        {
            try
            {
                // 验证参数
                if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(userType))
                {
                    return ResultHelper.Error("用户ID和用户类型不能为空");
                }

                var profile = await _profileService.GetUserProfileAsync(userId, userType);
                return ResultHelper.Success(profile);
            }
            catch (Exception ex)
            {
                return ResultHelper.Error($"获取个人信息失败: {ex.Message}");
            }
        }

        [HttpPost("submit-update-apply")]
        public async Task<ApiResult> SubmitUpdateApply([FromBody] UpdateInformationApplyDto dto)
        {
            try
            {
                // 验证参数
                if (string.IsNullOrEmpty(dto.UserId) || string.IsNullOrEmpty(dto.UserType))
                {
                    return ResultHelper.Error("用户ID和用户类型不能为空");
                }

                // 验证是否至少修改了一项
                if (string.IsNullOrEmpty(dto.NewProfile) && string.IsNullOrEmpty(dto.NewPhoto))
                {
                    return ResultHelper.Error("至少需要修改一项信息");
                }

                // 验证修改原因
                if (string.IsNullOrEmpty(dto.Information))
                {
                    return ResultHelper.Error("请输入修改原因");
                }

                var result = await _profileService.SubmitUpdateApplyAsync(dto);
                return ResultHelper.Success(result);
            }
            catch (Exception ex)
            {
                return ResultHelper.Error($"提交修改申请失败: {ex.Message}");
            }
        }
    }
}