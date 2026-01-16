using System;

namespace Model.Dto.Competition
{
    // 竞赛处理参数
    public class CompetitionHandleParams
    {
        public string ContestId { get; set; } = string.Empty;        // 竞赛ID
        public string Decision { get; set; } = string.Empty;         // 处理决定 (Y:同意, N:拒绝, P:处理中)
        public string ReviewComments { get; set; } = string.Empty;   // 审核意见
        public int ReviewerId { get; set; }                          // 处理的管理员ID
    }

    // 竞赛处理搜索参数
    public class CompetitionHandleSearchParams
    {
        public string? ContestId { get; set; }      // 竞赛ID
        public string? Name { get; set; }           // 竞赛名称
        public string? Grade { get; set; }          // 竞赛等级
        public string? State { get; set; }          // 处理状态
    }

    // 竞赛处理列表项
    public class CompetitionHandleItem
    {
        public string contestId { get; set; } = string.Empty;        // 竞赛ID
        public string name { get; set; } = string.Empty;             // 竞赛名称
        public DateTime contestTime { get; set; }                    // 竞赛举办时间
        public string grade { get; set; } = string.Empty;            // 竞赛等级
        public string url { get; set; } = string.Empty;              // 竞赛官网链接
        public string information { get; set; } = string.Empty;      // 竞赛描述信息
        public int numbers { get; set; }                             // 报名人数
        public DateTime createTime { get; set; }                     // 创建时间
        public DateTime updateTime { get; set; }                     // 更新时间
        public string state { get; set; } = string.Empty;            // 最终决定
        public DateTime? reviewTime { get; set; }                    // 审核时间
        public string reviewComments { get; set; } = string.Empty;   // 审核意见
    }

    // 批量操作参数
    public class CompetitionBatchParams
    {
        public List<string> Ids { get; set; } = new List<string>();
    }

    // 单个操作参数
    public class CompetitionSingleParams
    {
        public string Id { get; set; } = string.Empty;
        public string ReviewComments { get; set; } = string.Empty;
        public int ReviewerId { get; set; }
    }
} 