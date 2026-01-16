using System;

namespace Model.Dto.ExamDelay
{
    // 缓考处理参数
    public class ExamDelayHandleParams
    {
        public string ApplyId { get; set; } = string.Empty;           // 申请ID
        public string Decision { get; set; } = string.Empty;          // 处理决定 (Y:同意, N:拒绝, P:处理中)
        public string ReviewComments { get; set; } = string.Empty;    // 审核意见
        public int ReviewerId { get; set; }                           // 处理的管理员ID
    }

    // 缓考处理搜索参数
    public class ExamDelayHandleSearchParams
    {
        public string? ApplyId { get; set; }         // 申请ID
        public string? StudentId { get; set; }       // 学生ID
        public string? CourseId { get; set; }        // 课程ID
        public string? State { get; set; }           // 处理状态
    }

    // 缓考处理列表项
    public class ExamDelayHandleItem
    {
        public string applyId { get; set; } = string.Empty;           // 申请ID
        public string studentId { get; set; } = string.Empty;         // 学生ID
        public string courseId { get; set; } = string.Empty;          // 课程ID
        public DateTime applyDate { get; set; }                       // 申请时间
        public string information { get; set; } = string.Empty;       // 申请内容
        public DateTime? reviewTime { get; set; }                     // 审核时间
        public string reviewComments { get; set; } = string.Empty;    // 审核意见
        public string state { get; set; } = string.Empty;             // 处理状态
    }

    // 批量操作参数
    public class ExamDelayBatchParams
    {
        public List<string> Ids { get; set; } = new List<string>();
    }

    // 单个操作参数
    public class ExamDelaySingleParams
    {
        public string Id { get; set; } = string.Empty;
        public string ReviewComments { get; set; } = string.Empty;
        public int ReviewerId { get; set; }
    }
}