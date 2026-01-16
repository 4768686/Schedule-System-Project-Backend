using System;
using System.ComponentModel.DataAnnotations;

namespace Model.Entitys
{
    /// <summary>
    /// 周课程安排实体
    /// </summary>
    public class WeeklyCourse
    {
        /// <summary>
        /// 课程ID
        /// </summary>
        [Key]
        public string CourseId { get; set; } = string.Empty;

        /// <summary>
        /// 班级ID
        /// </summary>
        [Key]
        public string ClassId { get; set; } = string.Empty;

        /// <summary>
        /// 教师ID
        /// </summary>
        public string TeacherId { get; set; } = string.Empty;

        /// <summary>
        /// 开始时间
        /// </summary>
        public string? StartTime { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        public string? EndTime { get; set; }

        /// <summary>
        /// 学生人数
        /// </summary>
        public int? StudentCount { get; set; }

        /// <summary>
        /// 星期几
        /// </summary>
        public string? DayOfWeek { get; set; }

        /// <summary>
        /// 学期
        /// </summary>
        public string? Semester { get; set; }

        /// <summary>
        /// 学年
        /// </summary>
        public string? Year { get; set; }
    }
}
