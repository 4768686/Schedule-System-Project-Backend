// IAllInfoService.cs
using Model.Dto.AllInfo;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Interface
{
    public interface IAllInfoService
    {
        Task<(List<AllInfoRes>, int)> GetUserList(string? name, string? majorName, string? gender,
            List<int>? userTypes, int pageIndex = 1, int pageSize = 10); // 修改为List<int>
    }
}