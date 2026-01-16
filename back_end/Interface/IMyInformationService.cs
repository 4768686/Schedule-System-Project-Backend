using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model.Other;

namespace Interface
{
    public interface IMyInformationService
    {
        Task<ApiResult> GetMyInformations(string? types = null,
                                         DateTime? startTime = null,
                                         int page = 1,
                                         int pageSize = 10);
    }
}