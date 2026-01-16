using System;

namespace Model.Dto.AdvisorInfo
{
    /// <summary>
    /// 导师信息编辑请求参数
    /// </summary>
    public class AdvisorInfoReq
    {
        /// <summary>
        /// 教师ID
        /// </summary>
        public string TeacherId { get; set; } = string.Empty;

        /// <summary>
        /// 教师姓名
        /// </summary>
        public string TeacherName { get; set; } = string.Empty;

        /// <summary>
        /// 专业名称
        /// </summary>
        public string MajorName { get; set; } = string.Empty;

        /// <summary>
        /// 个人简介
        /// </summary>
        public string? Information { get; set; }

        /// <summary>
        /// 联系电话
        /// </summary>
        public string? Telephone { get; set; }

        /// <summary>
        /// 电子邮箱
        /// </summary>
        public string? Email { get; set; }
    }
}
