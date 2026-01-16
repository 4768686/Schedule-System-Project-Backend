using SqlSugar;
using System;

namespace Model.Entitys
{
    [SugarTable("TAKES", "SCHEDULE")]
    public class Takes
    {
        [SugarColumn(IsPrimaryKey = true, ColumnName = "STUDENT_ID")]
        public string StudentId { get; set; } = null!;

        [SugarColumn(IsPrimaryKey = true, ColumnName = "COURSE_ID")]
        public string CourseId { get; set; } = null!;

        [SugarColumn(IsPrimaryKey = true, ColumnName = "CLASS_ID")]
        public string ClassId { get; set; } = null!;

        [SugarColumn(IsPrimaryKey = true, ColumnName = "SEMESTER")]
        public int Semester { get; set; }

        [SugarColumn(IsPrimaryKey = true, ColumnName = "YEAR")]
        public int Year { get; set; }
        [SugarColumn( ColumnName = "GRADE")]
        public string Grade { get; set; } = null!;

        [SugarColumn(ColumnName = "STATE")]
        public string State { get; set; }

        [SugarColumn(ColumnName = "PAPER")]
        public byte[] Paper { get; set; } = new byte[0];
    }
}
