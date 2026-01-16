using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


//Res Req   Res 服务器-->客户端     Req  客户端-->服务器
namespace Model.Dto.User
{
    public class UserRes
    {
        public string Id { get; set; }
        public string Name { get; set; } = null!;
        public string? NickName { get; set; }
        public int UserType { get; set; }
    }

    
}
