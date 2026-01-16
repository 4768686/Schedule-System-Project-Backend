using System;
using Newtonsoft.Json;

namespace Model.Dto.AdvisorInfo
{
    /// <summary>
    /// 导师信息响应数据
    /// </summary>
    public class AdvisorInfoRes
    {
        /// <summary>
        /// 教师ID
        /// </summary>
        [JsonProperty("teacherId")]
        public string TeacherId { get; set; } = string.Empty;

        /// <summary>
        /// 教师姓名
        /// </summary>
        [JsonProperty("teacherName")]
        public string TeacherName { get; set; } = string.Empty;

        /// <summary>
        /// 专业名称
        /// </summary>
        [JsonProperty("majorName")]
        public string MajorName { get; set; } = string.Empty;

        /// <summary>
        /// 个人简介
        /// </summary>
        [JsonProperty("information")]
        public string? Information { get; set; }

        /// <summary>
        /// 联系电话
        /// </summary>
        [JsonProperty("telephone")]
        public string? Telephone { get; set; }

        /// <summary>
        /// 电子邮箱
        /// </summary>
        [JsonProperty("email")]
        public string? Email { get; set; }
    }
}
