using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Dto.Role
{
    public class RoleReq
    {
        public string? Name { get; set; }
        public string? Discription { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; } 
    }
}
