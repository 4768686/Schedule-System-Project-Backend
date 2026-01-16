using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Model.Entitys
{
    public class Sign
    {
        [SugarColumn(IsPrimaryKey = true, ColumnName = "SIGN_ID")] 
        public string SignId { get; set; } = null!;

        [SugarColumn(IsPrimaryKey = true, ColumnName = "COURSE_ID")]
        public string CourseId { get; set; } = null!;

        [SugarColumn(IsPrimaryKey = true, ColumnName = "CLASS_ID")]
        public string ClassId { get; set; } = null!;

        [SugarColumn(IsPrimaryKey = true, ColumnName = "STUDENT_ID")]
        public string StudentId { get; set; } = null!;

        [SugarColumn(ColumnName = "STUDENT_NAME")]
        public string StudentName { get; set; } = null!;

        [SugarColumn(ColumnName = "SIGN_TIME")]
        public string SignTime { get; set; } = null!;
    }
}
