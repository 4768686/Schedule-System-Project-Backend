using Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Model.Dto.Role;
using Model.Other;
using WebAPI.Config;

namespace WebAPI.Controllers
{
    [Route("api/role")]
    public class RoleController : BaseController
    {
        private readonly IRoleService _roleService;
        public RoleController(IRoleService roleService)
        {
            _roleService = roleService;
        }

        [HttpPost("add")]
        public async Task<ApiResult> AddRole(RoleAdd req)
        {
            userId = HttpContext.User.Claims.ToList()[0].Value; //获取用户ID
            return ResultHelper.Success(await _roleService.AddRole(req,userId));
        }

        [HttpPost("edit")]
        public async Task<ApiResult> EditRole(RoleEdit req)
        {
            userId = HttpContext.User.Claims.ToList()[0].Value; 
            return ResultHelper.Success(await _roleService.EditRole(req, userId));
        }
        [HttpGet("delete")]
        public async Task<ApiResult> DeleteRole(string id)
        {
            userId = HttpContext.User.Claims.ToList()[0].Value; 
            return ResultHelper.Success(await _roleService.DeleteRole(id));
        }
        [HttpGet("batchdel")]
        public async Task<ApiResult> BatchDelRole(string ids)
        {
            userId = HttpContext.User.Claims.ToList()[0].Value; 
            return ResultHelper.Success(await _roleService.BatchDelRole(ids));
        }

        [HttpPost("get")]
        public async Task<ApiResult> GetRoles(RoleReq req)
        {
            userId = HttpContext.User.Claims.ToList()[0].Value; 
            return ResultHelper.Success(await _roleService.GetRoles(req, userId));
        }


    }
}
