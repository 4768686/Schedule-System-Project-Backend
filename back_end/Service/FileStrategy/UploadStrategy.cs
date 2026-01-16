using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.FileStrategy
{
    public class UploadStrategy : Strategy
    {
        public override async Task<string> upload(List<IFormFile> formFiles)
        {
            throw new NotImplementedException();
        }
    }
}
