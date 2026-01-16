using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Dto.InformationApply
{
    public class InformationHandleReq
    {
        [Required(ErrorMessage = "申请ID不能为空")]
        public string InfoApplyId { get; set; }

        [Required(ErrorMessage = "审核决定不能为空")]
        [RegularExpression("Y|R", ErrorMessage = "审核决定只能是Y(通过)或R(拒绝)")]
        public string FinalDecision { get; set; }  // Y-通过, R-拒绝

        [StringLength(500, ErrorMessage = "审核意见长度不能超过500个字符")]
        public string ReviewComments { get; set; }
    }
}
