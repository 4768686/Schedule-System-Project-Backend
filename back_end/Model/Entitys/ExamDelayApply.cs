using System;
using SqlSugar;

namespace Model.Entitys
{
    [SugarTable("SCHEDULE.EXAM_DELAY_APPLY_STOA", TableDescription = "学生缓考申请表")]
    public class ExamDelayApply
    {
        [SugarColumn(IsPrimaryKey = true, ColumnName = "APPLY_ID", ColumnDescription = "申请ID，主键")]
        public string ApplyId { get; set; } = string.Empty;

        [SugarColumn(ColumnName = "STUDENT_ID", ColumnDescription = "学生ID，外键")]
        public string StudentId { get; set; } = string.Empty;

        [SugarColumn(ColumnName = "COURSE_ID", ColumnDescription = "课程ID，外键")]
        public string CourseId { get; set; } = string.Empty;

        [SugarColumn(ColumnName = "APPLY_DATE", ColumnDescription = "申请时间，默认当前时间")]
        public DateTime ApplyDate { get; set; } = DateTime.Now;

        [SugarColumn(ColumnName = "INFORMATION", ColumnDescription = "申请内容")]
        public string Information { get; set; } = string.Empty;

        [SugarColumn(ColumnName = "REVIEW_TIME", ColumnDescription = "审核时间")]
        public DateTime? ReviewTime { get; set; }

        [SugarColumn(ColumnName = "REVIEW_COMMENTS", ColumnDescription = "审核意见")]
        public string? ReviewComments { get; set; }

        [SugarColumn(ColumnName = "STATE", ColumnDescription = "状态（Y=同意/N=拒绝/P=处理中）")]
        public string? State { get; set; } = "P";
    }
}