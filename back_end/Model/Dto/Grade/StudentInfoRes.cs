namespace Model.Dto.Grade
{
    /// <summary>
    /// 学生信息响应DTO
    /// </summary>
    public class StudentInfoRes
    {
        /// <summary>
        /// 学生ID
        /// </summary>
        public string studentId { get; set; } = string.Empty;

        /// <summary>
        /// 学生姓名
        /// </summary>
        public string studentName { get; set; } = string.Empty;

        /// <summary>
        /// 总学分
        /// </summary>
        public int totalCredits { get; set; } = 0;

        /// <summary>
        /// 平均绩点
        /// </summary>
        public decimal gpa { get; set; } = 0;
    }
}
