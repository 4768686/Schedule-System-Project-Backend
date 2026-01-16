namespace Model.Dto.AdvisorApply
{
    /// <summary>
    /// 导师申请审核请求参数
    /// </summary>
    public class AdvisorApplyReviewReq
    {
        /// <summary>
        /// 申请ID
        /// </summary>
        public string ApplyId { get; set; } = string.Empty;

        /// <summary>
        /// 审核意见
        /// </summary>
        public string? ReviewComments { get; set; }

        /// <summary>
        /// 最终决定（Y=同意/N=拒绝）
        /// </summary>
        public string FinalDecision { get; set; } = string.Empty;
    }
}
