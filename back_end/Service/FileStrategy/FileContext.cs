using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.FileStrategy
{
    //文件操作上下文类
    public class FileContext
    {
        private Strategy _strategy;
        private List<IFormFile> _formFiles;

        public FileContext(Strategy strategy,List<IFormFile> formFiles)
        {
            _strategy = strategy;
            _formFiles = formFiles;
        }

        public async Task<string> ContextInterface()
        {
            return await _strategy.upload(_formFiles);
        }
    }
}
