
namespace Model.Dto.TeachingApply
{
    /// <summary>
    /// 教师授课申请响应
    /// </summary>
    public class TeachingApplyRes
    {
        public string ApplyId { get; set; }
        public string TeacherId { get; set; }
        public string TeacherName { get; set; }
        public string CourseId { get; set; }
        public string CourseName { get; set; }
        public DateTime ApplyTime { get; set; }
        public string Information { get; set; }
        public DateTime? ReviewTime { get; set; }
        public string? ReviewComments { get; set; }
        public string State { get; set; }
        public string StateText { get; set; }
    }

    /// <summary>
    /// 课程信息响应
    /// </summary>
    public class CourseInfoRes
    {
        public string CourseId { get; set; }
        public string Name { get; set; }
        public string IsSelect { get; set; }
        public string IsExam { get; set; }
        public string? Information { get; set; }
        public int Credits { get; set; }
        public int CourseBeginWeek { get; set; }
        public int CourseEndWeek { get; set; }
    }
}