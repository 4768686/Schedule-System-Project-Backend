using System;
using SqlSugar;

namespace Model.Entitys
{
    [SugarTable("SCHEDULE.CONTEST", TableDescription = "竞赛信息表")]
    public class Contest
    {
        [SugarColumn(IsPrimaryKey = true, ColumnName = "CONTEST_ID", ColumnDescription = "竞赛ID，主键")]
        public string ContestId { get; set; } = string.Empty;

        [SugarColumn(ColumnName = "NAME", ColumnDescription = "竞赛名称")]
        public string Name { get; set; } = string.Empty;

        [SugarColumn(ColumnName = "CONTEST_TIME", ColumnDescription = "竞赛举办时间")]
        public DateTime ContestTime { get; set; }

        [SugarColumn(ColumnName = "GRADE", ColumnDescription = "竞赛等级")]
        public string? Grade { get; set; }

        [SugarColumn(ColumnName = "URL", ColumnDescription = "竞赛官网链接")]
        public string? Url { get; set; }

        [SugarColumn(ColumnName = "INFORMATION", ColumnDescription = "竞赛描述信息")]
        public string? Information { get; set; }

        [SugarColumn(ColumnName = "NUMBERS", ColumnDescription = "报名人数")]
        public int Numbers { get; set; } = 0;

        [SugarColumn(ColumnName = "CREATE_TIME", ColumnDescription = "创建时间")]
        public DateTime CreateTime { get; set; } = DateTime.Now;

        [SugarColumn(ColumnName = "UPDATE_TIME", ColumnDescription = "更新时间")]
        public DateTime UpdateTime { get; set; } = DateTime.Now;

        [SugarColumn(ColumnName = "STATE", ColumnDescription = "处理状态")]
        public string? State { get; set; }

        [SugarColumn(ColumnName = "REVIEW_TIME", ColumnDescription = "审核时间")]
        public DateTime? ReviewTime { get; set; }

        [SugarColumn(ColumnName = "REVIEW_COMMENTS", ColumnDescription = "审核意见")]
        public string? ReviewComments { get; set; }
    }
} 