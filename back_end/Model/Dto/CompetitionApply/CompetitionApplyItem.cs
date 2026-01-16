using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Dto.CompetitionApply
{
    public class CompetitionApplyItem
    {
        public string ApplyId { get; set; } = string.Empty;          // 申请ID
        public string StudentId { get; set; } = string.Empty;        // 学生ID
        public string StudentName { get; set; } = string.Empty;      // 学生姓名
        public string ContestId { get; set; } = string.Empty;        // 竞赛ID
        public string ContestName { get; set; } = string.Empty;      // 竞赛名称
        public string ContestGrade { get; set; } = string.Empty;     // 竞赛等级
        public DateTime ContestTime { get; set; }                    // 竞赛举办时间
        public DateTime RegistrationDeadline { get; set; }           // 报名截止时间
        public string ContestType { get; set; } = string.Empty;      // 竞赛类型
        public int MaxParticipants { get; set; }                     // 最大参与人数
        public string ApplyReason { get; set; } = string.Empty;      // 申请理由
        public string ContactInfo { get; set; } = string.Empty;      // 联系方式
        public DateTime ApplyTime { get; set; }                      // 申请时间
        public string State { get; set; } = string.Empty;            // 申请状态
        public string StateText { get; set; } = string.Empty;        // 状态文本
        public DateTime? ReviewTime { get; set; }                    // 审核时间
        public string ReviewComments { get; set; } = string.Empty;   // 审核意见
    }
}
