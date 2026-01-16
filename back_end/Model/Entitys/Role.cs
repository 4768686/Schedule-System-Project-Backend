using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Entitys
{
    public class Role
    {
        public string? Id { get; set; } // Add the missing `Id` property
        public string RoleId { get; set; }
        public string CreateUserId { get; set; }
        public DateTime CreateDate { get; set; }
        public bool IsDelete { get; set; }
        public string ModifyUserId { get; set; }
        public DateTime ModifyDate { get; set; }
        public string Name { get; set; }
        public int Discription { get; set; }
        public int Order { get; set; }
    }
}
