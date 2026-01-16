using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// 考试申请表 (老师 -> 管理员)
namespace Model.Entitys
{
    [SugarTable("EXAM_APPLY_TTOA", "SCHEDULE")]
    public class ExamApply
    {
        [SugarColumn(IsPrimaryKey = true, ColumnName = "APPLY_ID")]
        public string ApplyId { get; set; } = null!;

        [SugarColumn(ColumnName = "COURSE_ID")]
        public string CourseId { get; set; } = null!;

        [SugarColumn(ColumnName = "TIME_SLOT_ID")]
        public string TimeSlotId { get; set; } = null!;

        [SugarColumn(ColumnName = "CLASSROOM_ID")]
        public string? ClassroomId { get; set; }

        [SugarColumn(ColumnName = "SEMESTER")]
        public int Semester { get; set; }

        [SugarColumn(ColumnName = "YEAR")]
        public int Year { get; set; }

        [SugarColumn(ColumnName = "PAPER")]
        public byte[]? Paper { get; set; }// 加密后的试卷文件二进制内容

        [SugarColumn(ColumnName = "PAPER_FILE_NAME")]
        public string? PaperFileName { get; set; }// 试卷的原始文件名,包含后缀

        [SugarColumn(ColumnName = "APPLY_DATE")]
        public DateTime ApplyDate { get; set; }

        [SugarColumn(ColumnName = "INFORMATION")]
        public string Information { get; set; } = null!;

        [SugarColumn(ColumnName = "REVIEW_TIME")]
        public DateTime? ReviewTime { get; set; }

        [SugarColumn(ColumnName = "REVIEW_COMMENTS")]
        public string? ReviewComments { get; set; }

        [SugarColumn(ColumnName = "STATE")]// 申请状态 (P: 处理中, Y: 已同意, N: 已驳回)
        public string State { get; set; } = "P";

        [SugarColumn(ColumnName = "WEEK")]
        public int  Week { get; set; } 


    }
}
