namespace Model.Dto.Grade
{
    /// <summary>
    /// 成绩统计响应DTO
    /// </summary>
    public class GradeStatsRes
    {
        /// <summary>
        /// 总课程数
        /// </summary>
        public int totalCourses { get; set; } = 0;

        /// <summary>
        /// 优秀数量
        /// </summary>
        public int excellentCount { get; set; } = 0;

        /// <summary>
        /// 良好数量
        /// </summary>
        public int goodCount { get; set; } = 0;

        /// <summary>
        /// 中等数量
        /// </summary>
        public int mediumCount { get; set; } = 0;

        /// <summary>
        /// 及格数量
        /// </summary>
        public int passCount { get; set; } = 0;

        /// <summary>
        /// 不及格数量
        /// </summary>
        public int failCount { get; set; } = 0;

        /// <summary>
        /// 及格率
        /// </summary>
        public decimal passRate { get; set; } = 0;

        /// <summary>
        /// 优秀率
        /// </summary>
        public decimal excellentRate { get; set; } = 0;
    }
}
