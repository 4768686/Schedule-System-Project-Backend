using Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration.UserSecrets;
using Model.Dto.Menu;
using Model.Other;
using WebAPI.Config;

namespace WebAPI.Controllers
{
    [Route("api/menu")]
    public class MenuController : BaseController
    {
        private readonly IMenuService _menuService;
        public MenuController(IMenuService menuService)
        {
            _menuService = menuService;
        }

        [HttpPost("add")]
        public async Task<ApiResult> AddMenu(MenuAdd req)
        {
            userId = HttpContext.User.Claims.ToList()[0].Value; // 获取用户ID
            return ResultHelper.Success(await _menuService.AddMenu(req, userId));
        }


        [HttpPost("edit")]
        public async Task<ApiResult> EditMenu(MenuEdit req)
        {
            userId = HttpContext.User.Claims.ToList()[0].Value; // 获取用户ID
            return ResultHelper.Success(await _menuService.EditMenu(req, userId));
        }

        [HttpGet("delete")]
        public async Task<ApiResult> DeleteMenu(string id)
        {
            return ResultHelper.Success(await _menuService.DeleteMenu(id));
        }

        [HttpGet("batchdel")]
        public async Task<ApiResult> BatchDelMenu(string ids)
        {
            return ResultHelper.Success(await _menuService.BatchDelMenu(ids));
        }

        [HttpPost("get")]
        public async Task<ApiResult> GetMenus(MenuReq req)
        {
            userId = HttpContext.User.Claims.ToList()[0].Value; // 获取用户ID
            return ResultHelper.Success(await _menuService.GetMenus(req, userId));
        }

        [HttpGet("setting")]
        public async Task<ApiResult> SettingMenu(string rid, string mids)
        {
            return ResultHelper.Success(await _menuService.SettingMenu(rid, mids));
        }
    }
}
