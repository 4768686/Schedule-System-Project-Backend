using System;
using SqlSugar;

namespace Model.Entitys
{
    [SugarTable("SCHEDULE.UPDATE_CLASS_APPLY_TTOA", TableDescription = "教师调课申请表")]
    public class UpdateClassApply
    {
        [SugarColumn(IsPrimaryKey = true, ColumnName = "APPLY_ID", ColumnDescription = "申请ID，主键")]
        public string ApplyId { get; set; } = string.Empty;

        [SugarColumn(ColumnName = "TEACHER_ID", ColumnDescription = "教师ID，外键")]
        public string TeacherId { get; set; } = string.Empty;

        [SugarColumn(ColumnName = "COURSE_ID", ColumnDescription = "课程ID，外键")]
        public string CourseId { get; set; } = string.Empty;

        [SugarColumn(ColumnName = "APPLY_TIME", ColumnDescription = "申请时间，默认当前时间")]
        public DateTime ApplyTime { get; set; } = DateTime.Now;

        [SugarColumn(ColumnName = "INFORMATION", ColumnDescription = "申请原因")]
        public string Information { get; set; } = string.Empty;

        [SugarColumn(ColumnName = "REVIEW_TIME", ColumnDescription = "审核时间")]
        public DateTime? ReviewTime { get; set; }

        [SugarColumn(ColumnName = "REVIEW_COMMENTS", ColumnDescription = "审核意见")]
        public string? ReviewComments { get; set; }

        [SugarColumn(ColumnName = "STATE", ColumnDescription = "状态（Y=同意/N=拒绝/P=处理中）")]
        public string State { get; set; } = "P";
    }
}