using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.FileStrategy
{
    // 文件操作类
    public abstract class Strategy
    {
        public abstract Task<string> upload(List<IFormFile> files);
    }
}
