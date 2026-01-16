namespace ScheduleSystemProject.Model.Dto.Advisor
{
    public class AdvisorApplyListItem
    {
        public int Id { get; set; }                    // 前端需要的序号字段
        public string ApplyId { get; set; } = string.Empty;          // 真正的申请ID，用于撤回
        public string TeacherId { get; set; } = string.Empty;        // 导师编号
        public string TeacherName { get; set; } = string.Empty;      // 导师名称
        public string ApplyTime { get; set; } = string.Empty;        // 申请时间
        public string ApplyReason { get; set; } = string.Empty;      // 申请理由
    }
}
