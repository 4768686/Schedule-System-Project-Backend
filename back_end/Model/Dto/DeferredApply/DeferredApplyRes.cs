using System;

namespace Model.Dto.DeferredApply
{
    // 缓考申请信息响应
    public class DeferredApplyRes
    {
        public string ApplyId { get; set; }
        public string StudentId { get; set; }
        public string CourseId { get; set; }
        public string? CourseName { get; set; }
        public DateTime ApplyDate { get; set; }
        public string Information { get; set; }
        public DateTime? ReviewTime { get; set; }
        public string? ReviewComments { get; set; }
        public string State { get; set; }
        public string? StateDescription { get; set; } // 状态描述
    }

    // 提交缓考申请结果响应
    public class SubmitDeferredApplyRes
    {
        public string ApplyId { get; set; }
        public string Message { get; set; }
    }
}
