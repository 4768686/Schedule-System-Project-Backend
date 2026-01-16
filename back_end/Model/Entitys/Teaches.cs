using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Model.Entitys
{
    public class Teaches
    {
        [SugarColumn(IsPrimaryKey = true, ColumnName = "TEACHER_ID")] // 显式指定字段名
        public string TeacherId { get; set; } = null!;

        [SugarColumn(IsPrimaryKey = true, ColumnName = "COURSE_ID")] // 显式指定字段名
        public string CourseId { get; set; } = null!;

        [SugarColumn(IsPrimaryKey = true, ColumnName = "CLASS_ID")] // 显式指定字段名
        public string ClassId { get; set; } = null!;

        [SugarColumn(ColumnName = "SEMESTER")]
        public string  Semester { get; set; } = null!;

        [SugarColumn(ColumnName = "YEAR")]
        public string  Year { get; set; } = null!;

    }
}
