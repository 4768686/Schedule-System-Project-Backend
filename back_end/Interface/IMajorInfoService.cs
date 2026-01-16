// IMajorInfoService.cs
using Model.Dto.MajorInfo;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Interface
{
    public interface IMajorInfoService
    {
        Task<List<MajorInfoRes>> GetMajorList();
    }
}