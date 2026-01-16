using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SqlSugar;

namespace Model.Entitys
{
    [Table("STUDENT", Schema = "SCHEDULE")]
    [SugarTable("STUDENT", "SCHEDULE")]
    public class StudentInfo
    {
        [Column("ID")]
        [SugarColumn(ColumnName = "ID")]
        [Required]
        [StringLength(10)]
        public string StudentId { get; set; }

        [Column("NAME")]
        [SugarColumn(ColumnName = "NAME")]
        [Required]
        [StringLength(30)]
        public string StudentName { get; set; }

        [Column("SEX")]
        [SugarColumn(ColumnName = "SEX")]
        [Required]
        [StringLength(10)]
        public string StudentSex { get; set; }

        [Column("MAJOR_ID")]
        [SugarColumn(ColumnName = "MAJOR_ID")]
        [Required]
        [StringLength(10)]
        public string MajorId { get; set; }

        [Column("START_YEAR")]
        [SugarColumn(ColumnName = "START_YEAR")]
        public int? StartYear { get; set; }

        [Column("END_YEAR")]
        [SugarColumn(ColumnName = "END_YEAR")]
        public int? EndYear { get; set; }

        [Column("TELEPHONE")]
        [SugarColumn(ColumnName = "TELEPHONE")]
        [Required]
        [StringLength(20)]
        public string Telephone { get; set; }

        [Column("EMAIL")]
        [SugarColumn(ColumnName = "EMAIL")]
        [Required]
        [StringLength(50)]
        public string Email { get; set; }

        [Column("GPA")]
        [SugarColumn(ColumnName = "GPA", ColumnDataType = "NUMBER(7,6)")]
        [Range(0.0, 5.0, ErrorMessage = "GPA值必须在0.0到5.0之间")]
        public decimal Gpa { get; set; }

        [Column("ATTEMPTED_CREDIT")]
        [SugarColumn(ColumnName = "ATTEMPTED_CREDIT", ColumnDataType = "NUMBER(5,2)")]
        public decimal AttemptedCredit { get; set; }

        [Column("EARNED_CREDIT")]
        [SugarColumn(ColumnName = "EARNED_CREDIT", ColumnDataType = "NUMBER(5,2)")]
        public decimal EarnedCredit { get; set; }
    }
}
