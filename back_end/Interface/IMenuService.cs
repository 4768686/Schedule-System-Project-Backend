using Model.Dto.Menu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface
{
    public interface IMenuService
    {
        // 添加菜单  
        Task<bool> AddMenu(MenuAdd req, string userId);
        Task<bool> EditMenu(MenuEdit req, string userId);
        Task<bool> DeleteMenu(string id);

        // 批量删除  
        Task<bool> BatchDelMenu(string ids);

        // 获取菜单列表  
        Task<List<MenuRes>> GetMenus(MenuReq req, string userId);

        Task<bool> SettingMenu(string rid, string mids);
    }
}
