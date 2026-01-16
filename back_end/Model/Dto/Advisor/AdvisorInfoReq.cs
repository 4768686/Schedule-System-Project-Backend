namespace ScheduleSystemProject.Model.Dto.Advisor
{
    public class AdvisorInfoReq
    {
        public string teacherId { get; set; } = string.Empty;
        public string teacherName { get; set; } = string.Empty;
        public string information { get; set; } = string.Empty;
        public string phone { get; set; } = string.Empty;      // 电话字段
        public string email { get; set; } = string.Empty;      // 邮箱字段
    }
}
