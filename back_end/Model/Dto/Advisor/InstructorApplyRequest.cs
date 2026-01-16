namespace ScheduleSystemProject.Model.Dto.Advisor
{
    public class InstructorApplyRequest
    {
        public string TeacherId { get; set; } = string.Empty;        // 导师编号
        public string Information { get; set; } = string.Empty;      // 申请理由
    }
}
