namespace Model.Dto.AdvisorApply
{
    /// <summary>
    /// 导师申请响应数据
    /// </summary>
    public class AdvisorApplyRes
    {
        /// <summary>
        /// 申请ID
        /// </summary>
        public string ApplyId { get; set; } = string.Empty;

        /// <summary>
        /// 教师ID
        /// </summary>
        public string TeacherId { get; set; } = string.Empty;

        /// <summary>
        /// 教师姓名
        /// </summary>
        public string TeacherName { get; set; } = string.Empty;

        /// <summary>
        /// 申请原因
        /// </summary>
        public string Information { get; set; } = string.Empty;

        /// <summary>
        /// 申请时间
        /// </summary>
        public DateTime ApplyTime { get; set; }

        /// <summary>
        /// 审核时间
        /// </summary>
        public DateTime? ReviewTime { get; set; }

        /// <summary>
        /// 审核意见
        /// </summary>
        public string? ReviewComments { get; set; }

        /// <summary>
        /// 最终决定（Y=同意/N=拒绝/P=处理中）
        /// </summary>
        public string? FinalDecision { get; set; }

        /// <summary>
        /// 状态描述
        /// </summary>
        public string StatusDescription => FinalDecision switch
        {
            "Y" => "已同意",
            "N" => "已拒绝",
            "P" => "处理中",
            _ => "未知状态"
        };
    }
}
