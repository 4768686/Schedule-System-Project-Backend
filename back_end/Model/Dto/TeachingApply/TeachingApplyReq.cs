using System.ComponentModel.DataAnnotations;

namespace Model.Dto.TeachingApply
{
    /// <summary>
    /// 提交教师授课申请请求
    /// </summary>
    public class SubmitTeachingApplyReq
    {
        [Required(ErrorMessage = "教师ID不能为空")]
        [StringLength(10, ErrorMessage = "教师ID长度不能超过10个字符")]
        public string TeacherId { get; set; }

        [Required(ErrorMessage = "课程ID不能为空")]
        [StringLength(10, ErrorMessage = "课程ID长度不能超过10个字符")]
        public string CourseId { get; set; }

        [Required(ErrorMessage = "申请理由不能为空")]
        [StringLength(4000, MinimumLength = 10, ErrorMessage = "申请理由长度必须在10-4000个字符之间")]
        public string Information { get; set; }
    }

    /// <summary>
    /// 批量提交申请请求
    /// </summary>
    public class BatchSubmitTeachingApplyReq
    {
        [Required(ErrorMessage = "教师ID不能为空")]
        public string TeacherId { get; set; }

        [Required(ErrorMessage = "课程ID列表不能为空")]
        public List<string> CourseIds { get; set; }

        [Required(ErrorMessage = "申请理由不能为空")]
        [StringLength(4000, MinimumLength = 10, ErrorMessage = "申请理由长度必须在10-4000个字符之间")]
        public string Information { get; set; }
    }

    /// <summary>
    /// 撤回申请请求
    /// </summary>
    public class WithdrawTeachingApplyReq
    {
        [Required(ErrorMessage = "申请ID不能为空")]
        public string ApplyId { get; set; }
    }

    /// <summary>
    /// 搜索申请请求
    /// </summary>
    public class TeachingApplySearchReq
    {
        public string? ApplyId { get; set; }
        public string? TeacherId { get; set; }
        public string? CourseId { get; set; }
        public string? State { get; set; } // Y, N, P
    }
}