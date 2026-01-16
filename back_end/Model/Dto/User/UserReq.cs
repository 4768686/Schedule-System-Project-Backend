using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Dto.User
{
    public class UserReq
    {        
        // 根据业务需求添加属性
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? NickName { get; set; }
        public int UserType { get; set; }
        public string Email { get; set; } = null!;
        public string? Image { get; set; }
        public DateTime CreatedTime { get; set; }
    }
}
