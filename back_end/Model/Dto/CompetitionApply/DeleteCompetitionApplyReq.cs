using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Dto.CompetitionApply
{
    // 删除竞赛申请请求
    public class DeleteCompetitionApplyReq
    {
        public string ApplyId { get; set; } = string.Empty;          // 申请ID
        public string UserId { get; set; } = string.Empty;           // 操作用户ID
        public string UserType { get; set; } = string.Empty;         // 操作用户类型
        public string DeleteReason { get; set; } = string.Empty;     // 删除原因
    }
}
