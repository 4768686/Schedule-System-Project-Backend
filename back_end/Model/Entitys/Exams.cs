using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Entitys
{
    [SugarTable("EXAMS", "SCHEDULE")]
    public class Exams
    {
        [SugarColumn(IsPrimaryKey = true, ColumnName = "EXAM_ID")]
        public string ExamId { get; set; } = null!;

        [SugarColumn(ColumnName = "COURSE_ID")]
        public string CourseId { get; set; } = null!;

        [SugarColumn(ColumnName = "TIME_SLOT_ID")]
        public string TimeSlotId { get; set; } = null!;

        [SugarColumn(ColumnName = "CLASSROOM_ID")]
        public string ClassroomId { get; set; } = null!;

        [SugarColumn(ColumnName = "SEMESTER")]
        public int Semester { get; set; }

        [SugarColumn(ColumnName = "YEAR")]
        public int Year { get; set; }
        [SugarColumn(ColumnName = "WEEK")]
        public int Week { get; set; }
    }
}
