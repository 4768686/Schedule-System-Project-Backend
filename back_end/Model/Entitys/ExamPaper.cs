using System;
using SqlSugar;

namespace Model.Entitys
{
    [SugarTable("SCHEDULE.EXAM_PAPERS", TableDescription = "试卷信息表")]
    public class ExamPaper
    {
        [SugarColumn(IsPrimaryKey = true, ColumnName = "EXAM_ID", ColumnDescription = "考试ID")]
        public string ExamId { get; set; } = string.Empty;

        [SugarColumn(ColumnName = "PAPER", ColumnDescription = "试卷信息")]
        public byte[]? Paper { get; set; }

        [SugarColumn(ColumnName = "COMMENT", ColumnDescription = "是否存在特殊情况（比如说AB卷等等）")]
        public string? Comment { get; set; }
    }
}