namespace Model.Dto.AdvisorApply
{
    /// <summary>
    /// 导师申请查询请求参数
    /// </summary>
    public class AdvisorApplyQueryReq
    {
        /// <summary>
        /// 教师ID
        /// </summary>
        public string? TeacherId { get; set; }

        /// <summary>
        /// 教师姓名
        /// </summary>
        public string? TeacherName { get; set; }

        /// <summary>
        /// 申请状态
        /// </summary>
        public string? Status { get; set; }
    }
}
