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
    [Table("TEACHER", Schema = "SCHEDULE")]
    [SugarTable("TEACHER", "SCHEDULE")]
    public class TeacherInfo
    {
        [Column("TEACHER_ID")]
        [SugarColumn(ColumnName = "TEACHER_ID")]
        [Required]
        [StringLength(10)]
        public string TeacherId { get; set; }

        [Column("TEACHER_NAME")]
        [SugarColumn(ColumnName = "TEACHER_NAME")]
        [Required]
        [StringLength(30)]
        public string TeacherName { get; set; }

        [Column("SEX")]
        [SugarColumn(ColumnName = "SEX")]
        [Required]
        [StringLength(10)]
        public string TeacherSex { get; set; }

        [Column("LEVEL")]
        [SugarColumn(ColumnName = "LEVEL")]
        [Required]
        [StringLength(20)]
        public string TeacherLevel { get; set; }

        [Column("MAJOR_ID")]
        [SugarColumn(ColumnName = "MAJOR_ID")]
        [Required]
        [StringLength(10)]
        public string MajorId { get; set; }

        [Column("START_YEAR")]
        [SugarColumn(ColumnName = "START_YEAR")]
        public int? StartYear { get; set; }

        [Column("WORK_YEAR")]
        [SugarColumn(ColumnName = "WORK_YEAR")]
        public int? WorkYear { get; set; }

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

        [Column("INFORMATION")]
        [SugarColumn(ColumnName = "INFORMATION")]
        [StringLength(255)]
        public string? Information { get; set; }
    }
}
