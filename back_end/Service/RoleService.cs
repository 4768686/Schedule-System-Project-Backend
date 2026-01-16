using AutoMapper;
using Interface;
using Microsoft.AspNetCore.Identity;
using Model.Dto.Role;
using Model.Entitys;
using Model.Other;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class RoleService : IRoleService
    {

        private readonly IMapper _mapper;
        private ISqlSugarClient _db { get; set; }

        public RoleService(IMapper mapper, ISqlSugarClient db)
        {
            _mapper = mapper;   
            _db = db;
        }
        public async Task<bool> AddRole(RoleAdd req, string userId)
        {
            Role info = _mapper.Map<Role>(req);
            info.Id = Guid.NewGuid().ToString();
            info.CreateUserId = userId;
            info.CreateDate = DateTime.Now;
            info.IsDelete = false;
            return await _db.Insertable(info).ExecuteCommandAsync() > 0;
        }

        public async Task<bool> BatchDelRole(string ids)
        {
            var list = _db.Queryable<Role>().Where(p => ids.Contains(p.Id.ToString()));
            return await _db.Deleteable<Role>(list).ExecuteCommandAsync() > 0;
        }

        public async Task<bool> DeleteRole(string id)
        {
            var info = _db.Queryable<Role>().First(p => p.Id == id);
            return await _db.Deleteable<Role>(info).ExecuteCommandAsync() > 0;
        }

        public async Task<bool> EditRole(RoleEdit req, string userId)
        {
            var info = _db.Queryable<Role>().First(p => p.Id == req.Id);
            _mapper.Map(req,info);
            info.ModifyUserId = userId;
            info.ModifyDate = DateTime.Now;
            return await _db.Updateable(info).ExecuteCommandAsync() > 0;
        }

        public async Task<PageInfo<RoleRes>> GetRoles(RoleReq req, string userId)
        {
            PageInfo<RoleRes> pageRes = new PageInfo<RoleRes>();
            int total = 0;
            var list = await _db.Queryable<Role>()
                .LeftJoin<Users>((r, u1) => r.CreateUserId == u1.Id)
                .LeftJoin<Users>((r, u1, u2) => r.ModifyUserId == u2.Id)
                .WhereIF(!string.IsNullOrEmpty(req.Name), u => u.Name.Contains(req.Name))
                .WhereIF(!string.IsNullOrEmpty(req.Discription), u => u.Discription.ToString().Contains(req.Discription))
                .OrderBy((r) => r.Order)
                .Select((r, u1, u2) => new RoleRes
                {
                    Name = r.Name,
                    CreateUserName = u1.Name,
                    ModifyUserName = u2.Name,
                }, true)
                .ToPageListAsync(req.PageIndex, req.PageSize, total);
            pageRes.Data = list;
            pageRes.Total = total;
            return await Task.FromResult(pageRes);
        }
    }
}
