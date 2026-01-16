// StudentInfoRes.cs
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Dto.AllInfo
{
    public class StudentInfoRes
    {
        public string StudentId { get; set; }
        public string StudentName { get; set; }
        public string StudentSex { get; set; }
        public string MajorId { get; set; }
        public string MajorName { get; set; }
        public int? StartYear { get; set; }
        public int? EndYear { get; set; }
        public string Telephone { get; set; }
        public string Email { get; set; }
        public decimal Gpa { get; set; }
        public decimal AttemptedCredit { get; set; }
        public decimal EarnedCredit { get; set; }
        public string? EducationLevel { get; set; } // 新增学历字段
        public bool IsGraduated { get; set; } // 计算是否毕业
    }
}