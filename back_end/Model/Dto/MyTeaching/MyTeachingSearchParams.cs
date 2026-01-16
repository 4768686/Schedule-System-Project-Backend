namespace Model.Dto.MyTeaching
{
    /// <summary>
    /// 我的授课搜索参数
    /// </summary>
    public class MyTeachingSearchParams
    {
        /// <summary>
        /// 教师ID
        /// </summary>
        public string TeacherId { get; set; } = "";

        /// <summary>
        /// 学年
        /// </summary>
        public string Year { get; set; } = "";

        /// <summary>
        /// 学期
        /// </summary>
        public string Semester { get; set; } = "";

        /// <summary>
        /// 周数
        /// </summary>
        public int? Week { get; set; }

        /// <summary>
        /// 课程ID
        /// </summary>
        public string? CourseId { get; set; }

        /// <summary>
        /// 班级名称
        /// </summary>
        public string? ClassName { get; set; }
    }
}
