namespace Model.Dto.Advisor
{
    public class AdvisorQueryRes
    {
        public string TeacherId { get; set; } = null!;
        public string TeacherName { get; set; } = null!;
        public string MajorId { get; set; } = null!;
        public string MajorName { get; set; } = null!;
        public string StartYear { get; set; } = null!;
        public string? Telephone { get; set; }
        public string? Email { get; set; }
        public string? Information { get; set; }
        public string Status { get; set; } = null!; // 导师状态
        public string? ApplyTime { get; set; } // 申请时间
        public string? ReviewComments { get; set; } // 审核意见
        public int StudentCount { get; set; } // 已带学生数量
    }
}
