using Model.Dto.Menu;
using Model.Dto.Role;
using Model.Other;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface
{
    public interface IRoleService
    {
        // 根据命名，增删查改
        Task<bool> AddRole(RoleAdd req,string userId);
        Task<bool> EditRole(RoleEdit req, string userId);
        Task<bool> DeleteRole(string id);

        // 批量删除  
        Task<bool> BatchDelRole(string ids);

        // 获取菜单列表  
        Task<PageInfo<RoleRes>> GetRoles(RoleReq req, string userId);

    }
}
