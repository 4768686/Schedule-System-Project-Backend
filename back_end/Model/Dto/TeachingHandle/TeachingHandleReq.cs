// 数据库课程设计（后端）/ScheduleSystemProject/back_end/Model/Dto/TeachingHandle/TeachingHandleReq.cs

using System.ComponentModel.DataAnnotations;

namespace Model.Dto.TeachingHandle
{
    /// <summary>
    /// 审核申请请求
    /// </summary>
    public class ApproveTeachingApplyReq
    {
        [Required(ErrorMessage = "申请ID不能为空")]
        public string ApplyId { get; set; }

        [Required(ErrorMessage = "审核意见不能为空")]
        [StringLength(255, MinimumLength = 1, ErrorMessage = "审核意见长度必须在1-255个字符之间")]
        public string ReviewComments { get; set; }
    }

    /// <summary>
    /// 拒绝申请请求
    /// </summary>
    public class RejectTeachingApplyReq
    {
        [Required(ErrorMessage = "申请ID不能为空")]
        public string ApplyId { get; set; }

        [Required(ErrorMessage = "拒绝理由不能为空")]
        [StringLength(255, MinimumLength = 1, ErrorMessage = "拒绝理由长度必须在1-255个字符之间")]
        public string ReviewComments { get; set; }
    }

    /// <summary>
    /// 批量处理申请请求
    /// </summary>
    public class BatchProcessTeachingApplyReq
    {
        [Required(ErrorMessage = "申请ID列表不能为空")]
        public List<string> ApplyIds { get; set; }

        [Required(ErrorMessage = "处理意见不能为空")]
        [StringLength(255, MinimumLength = 1, ErrorMessage = "处理意见长度必须在1-255个字符之间")]
        public string ReviewComments { get; set; }
    }

    /// <summary>
    /// 删除申请请求
    /// </summary>
    public class DeleteTeachingApplyReq
    {
        [Required(ErrorMessage = "申请ID不能为空")]
        public string ApplyId { get; set; }
    }

    /// <summary>
    /// 批量删除申请请求
    /// </summary>
    public class BatchDeleteTeachingApplyReq
    {
        [Required(ErrorMessage = "申请ID列表不能为空")]
        public List<string> ApplyIds { get; set; }
    }

    /// <summary>
    /// 搜索处理申请请求
    /// </summary>
    public class TeachingHandleSearchReq
    {
        public string? ApplyId { get; set; }
        public string? TeacherId { get; set; }
        public string? CourseId { get; set; }
        public string? State { get; set; } // Y, N, P
    }
}