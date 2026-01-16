using SqlSugar;
using System;

namespace Model.Entitys
{
    [SugarTable("SELECTION", "SCHEDULE")]
    public class Selection
    {
        [SugarColumn(ColumnName = "SELECTION_ID", IsPrimaryKey = true)]
        public string SelectionId { get; set; } = null!;

        [SugarColumn(ColumnName = "BEGIN_TIME")]
        public DateTime BeginTime { get; set; }

        [SugarColumn(ColumnName = "END_TIME")]
        public DateTime EndTime { get; set; }

        [SugarColumn(ColumnName = "INFORMATION")]
        public string? Information { get; set; }

        [SugarColumn(ColumnName = "TYPE")]
        public int Type { get; set; }

        [SugarColumn(ColumnName = "SEMESTER")]
        public int Semester { get; set; }

        [SugarColumn(ColumnName = "YEAR")]
        public int Year { get; set; }

        [SugarColumn(ColumnName = "IS_PROCESSED")]
        public string IsProcessed { get; set; } = "0"; // 默认未处理
    }
}