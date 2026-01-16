using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// TeacherInfoReq.cs
namespace Model.Dto.AllInfo
{
    public class TeacherInfoReq
    {
        public string TeacherName { get; set; }
        public string MajorId { get; set; }
        public string TeacherSex { get; set; }
        public string TeacherLevel { get; set; }
        public int StartYear { get; set; }  // 新增
        public int? WorkYear { get; set; }   // 新增
        public string Email { get; set; }
        public string Telephone { get; set; }
    }
}
