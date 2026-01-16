namespace Model.Dto.Grade
{
    /// <summary>
    /// 成绩信息响应DTO
    /// </summary>
    public class GradeInfoRes
    {
        /// <summary>
        /// 课程ID
        /// </summary>
        public string courseId { get; set; } = string.Empty;

        /// <summary>
        /// 课程名称
        /// </summary>
        public string courseName { get; set; } = string.Empty;

        /// <summary>
        /// 学分
        /// </summary>
        public int credits { get; set; } = 0;

        /// <summary>
        /// 成绩等级
        /// </summary>
        public string? grade { get; set; } = string.Empty;

        /// <summary>
        /// 学期
        /// </summary>
        public string semester { get; set; } = string.Empty;

        /// <summary>
        /// 学年
        /// </summary>
        public string year { get; set; } = string.Empty;

        /// <summary>
        /// 班级ID
        /// </summary>
        public string classId { get; set; } = string.Empty;

        /// <summary>
        /// 学期GPA
        /// </summary>
        public decimal semesterGpa { get; set; } = 0;
    }
}
