using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Entitys
{
    [SugarTable("STUDENT", "SCHEDULE")]
    public class Student
    {
        [SugarColumn(IsPrimaryKey = true, ColumnName = "ID")]
        public string Id { get; set; } = null!;

        [SugarColumn(ColumnName = "NAME")]
        public string Name { get; set; } = null!;

        [SugarColumn(ColumnName = "MAJOR_ID")]
        public string MajorId { get; set; } = null!;

        [SugarColumn(ColumnName = "START_YEAR")]
        public int? StartYear { get; set; }

        [SugarColumn(ColumnName = "END_YEAR")]
        public int? EndYear { get; set; }

        [SugarColumn(ColumnName = "TELEPHONE")]
        public string Telephone { get; set; } = null!;

        [SugarColumn(ColumnName = "EMAIL")]
        public string Email { get; set; } = null!;

        [SugarColumn(ColumnName = "INFORMATION")]
        public string Information { get; set; } = null!;

        [SugarColumn(ColumnName = "GPA")]
        public decimal? Gpa { get; set; }

        [SugarColumn(ColumnName = "ATTEMPTED_CREDIT")]
        public decimal? AttemptedCredit { get; set; }

        [SugarColumn(ColumnName = "EARNED_CREDIT")]
        public decimal? EarnedCredit { get; set; }
        [SugarColumn(ColumnName = "SEX")]
        public string Sex { get; set; } = null!;
    }
}
