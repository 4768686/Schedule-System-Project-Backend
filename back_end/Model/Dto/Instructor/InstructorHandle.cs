using System;

namespace Model.Dto.Instructor
{
    // 导师申请处理参数
    public class InstructorHandleParams
    {
        public string ApplyId { get; set; } = string.Empty;              // 申请ID
        public string Decision { get; set; } = string.Empty;             // 处理决定 (Y:同意, N:拒绝, P:处理中)
        public string ReviewComments { get; set; } = string.Empty;       // 审核意见
        public int ReviewerId { get; set; }                              // 处理的管理员ID
    }

    // 导师申请处理搜索参数
    public class InstructorHandleSearchParams
    {
        public string? ApplyId { get; set; }          // 申请ID
        public string? TeacherId { get; set; }        // 教师ID
        public string? FinalDecision { get; set; }    // 最终决定
    }

    // 导师申请处理列表项
    public class InstructorHandleItem
    {
        public string applyId { get; set; } = string.Empty;              // 申请ID
        public string teacherId { get; set; } = string.Empty;            // 教师ID
        public string teacherName { get; set; } = string.Empty;          // 教师名称
        public string information { get; set; } = string.Empty;          // 申请原因
        public DateTime applyTime { get; set; }                          // 申请时间
        public DateTime? reviewTime { get; set; }                        // 审核时间
        public string reviewComments { get; set; } = string.Empty;       // 审核意见
        public string finalDecision { get; set; } = string.Empty;        // 最终决定
    }

    // 批量操作参数
    public class InstructorBatchParams
    {
        public List<string> Ids { get; set; } = new List<string>();
    }

    // 单个操作参数
    public class InstructorSingleParams
    {
        public string Id { get; set; } = string.Empty;
        public string ReviewComments { get; set; } = string.Empty;
        public int ReviewerId { get; set; }
    }
}