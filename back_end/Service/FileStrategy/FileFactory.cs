using Model.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.FileStrategy
{
    //对象实例化工厂类  
    public class FileFactory
    {
        public static Strategy CreateStrategy(UploadMode mode)
        {
            switch (mode)
            {
                case UploadMode.Qiniu:
                    return new UploadStrategy();
                case UploadMode.Local:
                    return new LocalStrategy();
                default:
                    return new LocalStrategy(); // 默认使用本地上传策略  
            }
        }
    }
}
