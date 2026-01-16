namespace Model.Dto.MyTeaching
{
    /// <summary>
    /// 我的授课响应类型
    /// </summary>
    public class MyTeachingRes
    {
        /// <summary>
        /// 课程ID
        /// </summary>
        public string courseId { get; set; } = "";

        /// <summary>
        /// 课程名称
        /// </summary>
        public string courseName { get; set; } = "";

        /// <summary>
        /// 班级名称
        /// </summary>
        public string className { get; set; } = "";

        /// <summary>
        /// 教室
        /// </summary>
        public string classroom { get; set; } = "";

        /// <summary>
        /// 星期几
        /// </summary>
        public int dayOfWeek { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        public string startTime { get; set; } = "";

        /// <summary>
        /// 结束时间
        /// </summary>
        public string endTime { get; set; } = "";

        /// <summary>
        /// 学年
        /// </summary>
        public string year { get; set; } = "";

        /// <summary>
        /// 学期
        /// </summary>
        public string semester { get; set; } = "";

        /// <summary>
        /// 周数
        /// </summary>
        public int week { get; set; }

        /// <summary>
        /// 节次
        /// </summary>
        public int period { get; set; }

        /// <summary>
        /// 学生ID
        /// </summary>
        public string studentId { get; set; } = "";

        /// <summary>
        /// 学生姓名
        /// </summary>
        public string studentName { get; set; } = "";

        /// <summary>
        /// 学生性别
        /// </summary>
        public string studentSex { get; set; } = "";

        /// <summary>
        /// 学生GPA
        /// </summary>
        public decimal studentGPA { get; set; }

        /// <summary>
        /// 学生已修学分
        /// </summary>
        public decimal studentCredits { get; set; }

        /// <summary>
        /// 学生专业ID
        /// </summary>
        public string studentMajorId { get; set; } = "";

        /// <summary>
        /// 学生专业名称
        /// </summary>
        public string studentMajorName { get; set; } = "";

        /// <summary>
        /// 学生入学年份
        /// </summary>
        public int studentStartYear { get; set; }

        /// <summary>
        /// 课程类型（必修/选修）
        /// </summary>
        public string courseType { get; set; } = "";

        /// <summary>
        /// 考核方式（考试/考查）
        /// </summary>
        public string assessmentType { get; set; } = "";

        /// <summary>
        /// 学分
        /// </summary>
        public decimal credits { get; set; }

        /// <summary>
        /// 起始周
        /// </summary>
        public int startWeek { get; set; }

        /// <summary>
        /// 结束周
        /// </summary>
        public int endWeek { get; set; }
    }
}
