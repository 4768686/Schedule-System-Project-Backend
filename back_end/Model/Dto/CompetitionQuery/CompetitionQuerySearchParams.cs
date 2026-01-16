using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Dto.CompetitionQuery
{
    // 竞赛查询搜索参数
    public class CompetitionQuerySearchParams
    {
        public string? ContestId { get; set; }      // 竞赛ID
        public string? Name { get; set; }           // 竞赛名称
        public string? Grade { get; set; }          // 竞赛等级
        public string? State { get; set; }          // 处理状态
        public DateTime? StartTime { get; set; }    // 开始时间
        public DateTime? EndTime { get; set; }      // 结束时间
        public string? UserId { get; set; }         // 用户ID（用于权限控制）
        public string? UserType { get; set; }       // 用户类型（用于权限控制）
    }
}
