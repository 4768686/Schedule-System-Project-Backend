using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Dto.CompetitionQuery
{
    // 竞赛查询结果项
    public class CompetitionQueryItem
    {
        public string ContestId { get; set; } = string.Empty;        // 竞赛ID
        public string Name { get; set; } = string.Empty;             // 竞赛名称
        public DateTime ContestTime { get; set; }                    // 竞赛举办时间
        public string Grade { get; set; } = string.Empty;            // 竞赛等级
        public string Url { get; set; } = string.Empty;              // 竞赛官网链接
        public string Information { get; set; } = string.Empty;      // 竞赛描述信息
        public int Numbers { get; set; }                             // 报名人数
        public DateTime CreateTime { get; set; }                     // 创建时间
        public string State { get; set; } = string.Empty;            // 处理状态
        public string StateText { get; set; } = string.Empty;        // 状态文本
    }
}
