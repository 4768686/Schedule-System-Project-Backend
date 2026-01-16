namespace Model.Dto.Advisor
{
    public class AdvisorQueryReq
    {
        public string? TeacherId { get; set; }
        public string? TeacherName { get; set; }
        public string? MajorId { get; set; }
        public string? MajorName { get; set; }
        public string? StartYear { get; set; }
        public string? Status { get; set; } // 导师状态：已申请、已通过、已拒绝等
    }
}
