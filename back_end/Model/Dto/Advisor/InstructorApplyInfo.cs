namespace ScheduleSystemProject.Model.Dto.Advisor
{
    public class InstructorApplyInfo
    {
        public string TeacherId { get; set; } = string.Empty;        // 导师编号
        public string ApplyId { get; set; } = string.Empty;          // 申请ID
        public string Information { get; set; } = string.Empty;      // 申请理由
        public string? ReviewTime { get; set; }                      // 审核时间
        public string? Reviewer { get; set; }                        // 审核人
        public string? Status { get; set; }                          // 审核状态
        public string ApplyTime { get; set; } = string.Empty;        // 申请时间
    }
}
