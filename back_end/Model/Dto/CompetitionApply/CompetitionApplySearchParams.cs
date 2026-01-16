using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Dto.CompetitionApply
{
    public class CompetitionApplySearchParams
    {
        public string? ApplyId { get; set; }        // 申请ID
        public string? StudentId { get; set; }      // 学生ID
        public string? TeacherId { get; set; }      // 教师ID（用于权限控制）
        public string? ContestId { get; set; }      // 竞赛ID
        public string? State { get; set; }          // 申请状态
        public DateTime? StartTime { get; set; }    // 开始时间
        public DateTime? EndTime { get; set; }      // 结束时间
    }
}
