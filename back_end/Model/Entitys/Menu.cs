using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Entitys
{
    public class Menu
    {
        public string? Id { get; set; }
        public string? Name { get; set; }
        public string? Index { get; set; }
        public string? FilePath { get; set; }
        public string? ParentId { get; set; }
        public int Order { get; set; }
        public bool IsEnable { get; set; }
        public string? Icon { get; set; }
        public string? Description { get; set; }
        public DateTime CreateDate { get; set; }
        public string? CreateUserId { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime ModifyDate { get; set; }
        public string ModifyUserId { get; set; }
    }
}
