// WeeklyScheduleItem.cs
public class WeeklyScheduleItem
{
    public string CourseId { get; set; }
    public string CourseName { get; set; }
    public string ClassName { get; set; }
    public string TeacherName { get; set; }
    public string Classroom { get; set; }
    public int DayOfWeek { get; set; }
    public string StartTime { get; set; }
    public string EndTime { get; set; }
    public string Campus { get; set; }
    public string Building { get; set; }
    public string RoomNumber { get; set; }
    public string Period { get; set; }
    public string WeekPattern { get; set; }
    public string Year { get; set; }
    public string Semester { get; set; }
    public int StudentCount { get; set; }
    // 新增课程详情字段
    public string CourseType { get; set; }
    public string AssessmentType { get; set; }
    public decimal Credits { get; set; }
    public string CourseInformation { get; set; }
}