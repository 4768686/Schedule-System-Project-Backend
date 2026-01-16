using System.ComponentModel.DataAnnotations;

namespace Model.Dto.InformationApply
{
    public class InformationApplyReq
    {
        [Required(ErrorMessage = "标题不能为空")]
        [StringLength(100, ErrorMessage = "标题长度不能超过100个字符")]
        public string Title { get; set; }

        [Required(ErrorMessage = "内容不能为空")]
        [StringLength(4000, ErrorMessage = "内容长度不能超过4000个字符")]
        public string Content { get; set; }

        [Required(ErrorMessage = "类型不能为空")]
        [StringLength(20, ErrorMessage = "类型长度不能超过20个字符")]
        [RegularExpression("通知|公告|新闻|文件|活动",
            ErrorMessage = "类型只能是通知、公告、新闻、文件、活动之一")]
        public string Types { get; set; }  // 必填字段

        [StringLength(255, ErrorMessage = "申请理由长度不能超过255个字符")]
        public string? ApplyComment { get; set; }
    }
}