using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// 教师监考安排表 (关系表)
namespace Model.Entitys
{
    [SugarTable("TEACHER_EXAM", "SCHEDULE")]
    public class TeacherExam
    {
        [SugarColumn(IsPrimaryKey = true, ColumnName = "TEACHER_ID")]
        public string TeacherId { get; set; } = null!;

        [SugarColumn(IsPrimaryKey = true, ColumnName = "EXAM_ID")]
        public string ExamId { get; set; } = null!;
    }
}
