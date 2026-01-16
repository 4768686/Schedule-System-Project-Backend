using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Model.Entitys
{
    public class Class
    {
        [SugarColumn(IsPrimaryKey = true, ColumnName = "CLASS_ID")] // 显式指定字段名
        public string ClassId { get; set; } = null!;

        [SugarColumn(IsPrimaryKey = true, ColumnName = "COURSE_ID")] // 显式指定字段名
        public string CourseId { get; set; } = null!;


        [SugarColumn(IsPrimaryKey = true, ColumnName = "SEMESTER")]
        public string Semester { get; set; } = null!;

        [SugarColumn(IsPrimaryKey = true, ColumnName = "YEAR")]
        public string Year { get; set; } = null!;

        [SugarColumn(ColumnName = "NAME")]
        public string Name { get; set; } = null!;

        [SugarColumn(ColumnName = "INFORMATION")]
        public string? Infomation { get; set; }

        [SugarColumn(ColumnName = "CAPACITY")]
        public int Capacity { get; set; }

    }
}
