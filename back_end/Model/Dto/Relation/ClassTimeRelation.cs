using SqlSugar;
using System;

namespace Model.Dto.Relation
{
    [SugarTable("CLASS_TIME", "SCHEDULE")]
    public class ClassTime
    {
        [SugarColumn(IsPrimaryKey = true, ColumnName = "COURSE_ID")]
        public string CourseId { get; set; } = null!;

        [SugarColumn(IsPrimaryKey = true, ColumnName = "CLASS_ID")]
        public string ClassId { get; set; } = null!;

        [SugarColumn(IsPrimaryKey = true, ColumnName = "SEMESTER")]
        public string Semester { get; set; }

        [SugarColumn(IsPrimaryKey = true, ColumnName = "YEAR")]
        public string Year { get; set; }

        [SugarColumn(IsPrimaryKey = true, ColumnName = "TIME_SLOT_ID")]
        public string TimeSlotId { get; set; } = null!;
    }
}