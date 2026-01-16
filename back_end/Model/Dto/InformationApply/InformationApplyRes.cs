using System;

namespace Model.Dto.InformationApply
{
    public class InformationApplyRes
    {
        public string InfoApplyId { get; set; }
        public string ApplicantId { get; set; }
        public DateTime ApplyTime { get; set; }
        public string Types { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public string? ApplyComment { get; set; }
        public DateTime? ReviewTime { get; set; }
        public string? ReviewContents { get; set; }
        public string FinalDecision { get; set; }
        public string? ReviewId { get; set; }
        public string? StatusText { get; set; }
    }
}