using System;

namespace Model.Dto.Exam
{
    // 试卷查询搜索参数
    public class ExamPaperSearchParams
    {
        public string? ExamId { get; set; }         // 考试ID
        public string? Comment { get; set; }        // 特殊情况说明
    }

    // 试卷列表项
    public class ExamPaperItem
    {
        public string examId { get; set; } = string.Empty;         // 考试ID
        public string comment { get; set; } = string.Empty;        // 特殊情况说明
    }

    // 试卷详情（包含文件内容）
    public class ExamPaperDetail
    {
        public string examId { get; set; } = string.Empty;         // 考试ID
        public string? paperContentBase64 { get; set; }            // 试卷文件内容（Base64编码）
        public string comment { get; set; } = string.Empty;        // 特殊情况说明
        public bool hasPaper { get; set; }                         // 是否有试卷文件
    }

    // 试卷下载结果
    public class ExamPaperDownloadResult
    {
        public string examId { get; set; } = string.Empty;         // 考试ID
        public string fileContent { get; set; } = string.Empty;    // Base64编码的文件内容
        public string fileName { get; set; } = string.Empty;       // 文件名
    }
}