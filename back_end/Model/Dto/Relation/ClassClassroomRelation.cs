using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Dto.Relation
{
    // ClassClassroomRelation.cs
    [SugarTable("CLASS_CLASSROOM", "SCHEDULE")]
    public class ClassClassroomRelation
    {
        [SugarColumn(IsPrimaryKey = true, ColumnName = "COURSE_ID", Length = 10)]
        public string CourseId { get; set; } = null!;

        // 关键修改：扩展ClassId长度并去除空格
        [SugarColumn(IsPrimaryKey = true, ColumnName = "CLASS_ID", Length = 2)]
        public string ClassId { get; set; } = null!;

        [SugarColumn(IsPrimaryKey = true, ColumnName = "SEMESTER")]
        public string Semester { get; set; }

        [SugarColumn(IsPrimaryKey = true, ColumnName = "YEAR")]
        public string Year { get; set; }

        [SugarColumn(ColumnName = "CLASSROOM_ID", Length = 10)]
        public string ClassroomId { get; set; } = null!;

        public string? EquipmentInfo { get; set; }
    }
}
