using System.ComponentModel.DataAnnotations;

namespace Model.Dto.DeferredApply
{
    // 提交缓考申请请求
    public class SubmitDeferredApplyReq
    {
        [Required(ErrorMessage = "学生ID不能为空")]
        public string StudentId { get; set; }

        [Required(ErrorMessage = "课程ID不能为空")]
        public string CourseId { get; set; }

        [Required(ErrorMessage = "申请理由不能为空")]
        [StringLength(4000, ErrorMessage = "申请理由不能超过4000个字符")]
        public string Information { get; set; }
    }
}
