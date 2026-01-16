namespace Model.Dto.WeeklyCourse
{
    /// <summary>
    /// 教师课表项
    /// </summary>
    public class TeacherScheduleItem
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
        /// 教师姓名
        /// </summary>
        public string teacherName { get; set; } = "";

        /// <summary>
        /// 学生数量
        /// </summary>
        public int studentCount { get; set; }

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
        /// 课程类型
        /// </summary>
        public string courseType { get; set; } = "";

        /// <summary>
        /// 学分
        /// </summary>
        public decimal credits { get; set; }

        /// <summary>
        /// 考核方式
        /// </summary>
        public string assessmentType { get; set; } = "";

        /// <summary>
        /// 校区
        /// </summary>
        public string campus { get; set; } = "";

        /// <summary>
        /// 教学楼
        /// </summary>
        public string building { get; set; } = "";

        /// <summary>
        /// 房间号
        /// </summary>
        public string roomNumber { get; set; } = "";

        /// <summary>
        /// 周次模式
        /// </summary>
        public string weekPattern { get; set; } = "";

        /// <summary>
        /// 节次
        /// </summary>
        public int period { get; set; }

        /// <summary>
        /// 是否当前周
        /// </summary>
        public bool isCurrentWeek { get; set; }
    }
}
