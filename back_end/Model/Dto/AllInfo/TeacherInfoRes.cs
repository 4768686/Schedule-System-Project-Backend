using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// TeacherInfoRes.cs
namespace Model.Dto.AllInfo
{
    public class TeacherInfoRes
    {
        public string TeacherId { get; set; }
        public string TeacherName { get; set; }
        public string TeacherSex { get; set; }
        public string TeacherLevel { get; set; }
        public string? MajorId { get; set; }
        public string? MajorName { get; set; }
        public int? StartYear { get; set; }  // 新增
        public int? WorkYear { get; set; }   // 新增
        public string Email { get; set; }
        public string Telephone { get; set; }
    }
}


