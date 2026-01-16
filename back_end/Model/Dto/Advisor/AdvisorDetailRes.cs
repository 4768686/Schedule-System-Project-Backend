namespace ScheduleSystemProject.Model.Dto.Advisor
{
    /// <summary>
    /// 导师详细信息响应
    /// </summary>
    public class AdvisorDetailRes
    {
        /// <summary>
        /// 导师ID
        /// </summary>
        public string AdvisorId { get; set; } = string.Empty;

        /// <summary>
        /// 姓名
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 性别
        /// </summary>
        public string Gender { get; set; } = string.Empty;

        /// <summary>
        /// 职称
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// 所属院系
        /// </summary>
        public string Department { get; set; } = string.Empty;

        /// <summary>
        /// 研究方向
        /// </summary>
        public string ResearchField { get; set; } = string.Empty;

        /// <summary>
        /// 邮箱
        /// </summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// 电话
        /// </summary>
        public string Phone { get; set; } = string.Empty;

        /// <summary>
        /// 办公室
        /// </summary>
        public string Office { get; set; } = string.Empty;

        /// <summary>
        /// 最大可带学生数
        /// </summary>
        public int MaxStudents { get; set; }

        /// <summary>
        /// 当前学生数
        /// </summary>
        public int CurrentStudents { get; set; }

        /// <summary>
        /// 可用名额
        /// </summary>
        public int AvailableSlots { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public string Status { get; set; } = string.Empty;

        /// <summary>
        /// 个人简介
        /// </summary>
        public string Biography { get; set; } = string.Empty;

        /// <summary>
        /// 教育背景
        /// </summary>
        public string Education { get; set; } = string.Empty;

        /// <summary>
        /// 工作经历
        /// </summary>
        public string WorkExperience { get; set; } = string.Empty;

        /// <summary>
        /// 科研成果
        /// </summary>
        public string ResearchAchievements { get; set; } = string.Empty;

        /// <summary>
        /// 获奖情况
        /// </summary>
        public string Awards { get; set; } = string.Empty;
    }
}
