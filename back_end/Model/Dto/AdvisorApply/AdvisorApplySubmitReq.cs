namespace Model.Dto.AdvisorApply
{
    /// <summary>
    /// 导师申请提交请求参数
    /// </summary>
    public class AdvisorApplySubmitReq
    {
        /// <summary>
        /// 教师ID
        /// </summary>
        public string TeacherId { get; set; } = string.Empty;

        /// <summary>
        /// 申请原因
        /// </summary>
        public string Information { get; set; } = string.Empty;
    }
}
