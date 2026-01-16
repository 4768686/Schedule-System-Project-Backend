using SqlSugar;
using System;

namespace Model.Entitys
{
    [SugarTable("CLASS_CLASSROOM", TableDescription = "教学班教室分配表")]
    public class Class_Classroom
    {
        [SugarColumn(IsPrimaryKey = true, ColumnName = "COURSE_ID")]
        public string CourseId { get; set; } = null!;

        [SugarColumn(IsPrimaryKey = true, ColumnName = "CLASS_ID")]
        public string ClassId { get; set; } = null!;

        [SugarColumn(IsPrimaryKey = true, ColumnName = "SEMESTER")]
        public string Semester { get; set; } = null!;

        [SugarColumn(IsPrimaryKey = true, ColumnName = "YEAR")]
        public string Year { get; set; } = null!;

        [SugarColumn(IsPrimaryKey = true, ColumnName = "CLASSROOM_ID")]
        public string ClassroomId { get; set; } = null!;
    }
}
