using System;
using SqlSugar;

namespace Model.Entitys
{
    [SugarTable("SCHEDULE.UPDATE_INFORMATION_APPLY", TableDescription = "个人信息修改申请表")]
    public class UpdateInformationApply
    {
        [SugarColumn(IsPrimaryKey = true, ColumnName = "APPLY_ID", ColumnDescription = "申请ID，主键")]
        public string ApplyId { get; set; } = string.Empty;

        [SugarColumn(ColumnName = "APPLICANT_ID", ColumnDescription = "申请人ID")]
        public string ApplicantId { get; set; } = string.Empty;

        [SugarColumn(ColumnName = "APPLICANT_TYPE", ColumnDescription = "申请人类型（学生/教师）")]
        public string ApplicantType { get; set; } = string.Empty;

        [SugarColumn(ColumnName = "APPLY_TIME", ColumnDescription = "申请时间，默认当前时间")]
        public DateTime ApplyTime { get; set; } = DateTime.Now;

        [SugarColumn(ColumnName = "INFORMATION", ColumnDescription = "修改原因")]
        public string Information { get; set; } = string.Empty;

        [SugarColumn(ColumnName = "NEW_PROFILE", ColumnDescription = "新个人简介")]
        public string? NewProfile { get; set; }

        [SugarColumn(ColumnName = "NEW_PHOTO", ColumnDescription = "新照片")]
        public byte[]? NewPhoto { get; set; }

        [SugarColumn(ColumnName = "REVIEW_TIME", ColumnDescription = "审核时间")]
        public DateTime? ReviewTime { get; set; }

        [SugarColumn(ColumnName = "REVIEW_COMMENTS", ColumnDescription = "审核意见")]
        public string? ReviewComments { get; set; }

        [SugarColumn(ColumnName = "FINAL_DECISION", ColumnDescription = "最终决定（Y=同意/N=拒绝/P=处理中）")]
        public string FinalDecision { get; set; } = "P";
    }
}