using SqlSugar;
using System;

namespace Model.Entitys
{
    [SugarTable("SCHEDULE.TEACHER", TableDescription = "教师信息表")]
    public class Teacher
    {
        [SugarColumn(IsPrimaryKey = true, ColumnName = "TEACHER_ID")]
        public string TeacherId { get; set; } = string.Empty;

        [SugarColumn(ColumnName = "TEACHER_NAME")]
        public string TeacherName { get; set; } = string.Empty;

        [SugarColumn(ColumnName = "MAJOR_ID")]
        public string? MajorId { get; set; }

        [SugarColumn(ColumnName = "START_YEAR")]
        public int? StartYear { get; set; }

        [SugarColumn(ColumnName = "WORK_YEAR")]
        public int? WorkYear { get; set; }

        [SugarColumn(ColumnName = "TELEPHONE")]
        public string? Telephone { get; set; }

        [SugarColumn(ColumnName = "EMAIL")]
        public string? Email { get; set; }

        [SugarColumn(ColumnName = "INFORMATION")]
        public string? Information { get; set; }
        [SugarColumn(ColumnName = "SEX")]
        public string? Sex { get; set; }
        [SugarColumn(ColumnName = "LEVEL")]
        public string? Level { get; set; }
    }
}
