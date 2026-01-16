using System;
using SqlSugar;

namespace Model.Entitys
{
    [SugarTable("SCHEDULE.INSTRUCTOR_APPLY", TableDescription = "导师申请表")]
    public class InstructorApply
    {
        [SugarColumn(IsPrimaryKey = true, ColumnName = "APPLY_ID", ColumnDescription = "申请ID，主键")]
        public string ApplyId { get; set; } = string.Empty;

        [SugarColumn(ColumnName = "TEACHER_ID", ColumnDescription = "申请成为导师的教师ID")]
        public string TeacherId { get; set; } = string.Empty;

        [SugarColumn(ColumnName = "INFORMATION", ColumnDescription = "申请原因")]
        public string Information { get; set; } = string.Empty;

        [SugarColumn(ColumnName = "APPLY_TIME", ColumnDescription = "申请时间")]
        public DateTime ApplyTime { get; set; } = DateTime.Now;

        [SugarColumn(ColumnName = "REVIEW_TIME", ColumnDescription = "审核时间")]
        public DateTime? ReviewTime { get; set; }

        [SugarColumn(ColumnName = "REVIEW_COMMENTS", ColumnDescription = "审核意见")]
        public string? ReviewComments { get; set; }

        [SugarColumn(ColumnName = "FINAL_DECISION", ColumnDescription = "最终决定（Y=同意/N=拒绝/P=处理中）")]
        public string? FinalDecision { get; set; } = "P";
    }
}