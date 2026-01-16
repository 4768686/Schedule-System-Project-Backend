using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SqlSugar;

namespace Model.Entitys
{
    [SugarTable("SELECTION_COURSE", "SCHEDULE")]
    public class SelectionCourse
    {
        [SugarColumn(ColumnName = "SELECTION_ID", IsPrimaryKey = true)]
        public string SelectionId { get; set; } = null!;

        [SugarColumn(ColumnName = "COURSE_ID", IsPrimaryKey = true)]
        public string CourseId { get; set; } = null!;

       
    }
}
