using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// 监考信息表
namespace Model.Entitys
{
    [SugarTable("INVIGILATE")]
    public class Invigilate
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true, ColumnName = "ID")]
        public int Id { get; set; }

        [SugarColumn(ColumnName = "TEACHER_ID")]
        public string TeacherId { get; set; } = null!;

        [SugarColumn(ColumnName = "COURSE_ID")]
        public string CourseId { get; set; } = null!;

        [SugarColumn(ColumnName = "CLASS_ID")]
        public string ClassId { get; set; } = null!;

        [SugarColumn(ColumnName = "EXAM_TIME")]
        public DateTime ExamTime { get; set; }

        [SugarColumn(ColumnName = "EXAM_LOCATION")]
        public string ExamLocation { get; set; } = null!;

        [SugarColumn(ColumnName = "STUDENT_COUNT")]
        public int StudentCount { get; set; }
    }
}
