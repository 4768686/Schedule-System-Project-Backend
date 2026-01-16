namespace Model.Dto.Classroom
{
    public class ClassroomUsageRes
    {
        public string ClassroomId { get; set; } = null!;
        public string RoomNumber { get; set; } = null!;
        public string BuildingName { get; set; } = null!;
        public string CampusName { get; set; } = null!;
        public int Capacity { get; set; }
        public string Type { get; set; } = null!;
        public bool IsOccupied { get; set; }
        public CourseInfoRes? CourseInfo { get; set; }
    }

    public class CourseInfoRes
    {
        public string CourseName { get; set; } = null!;
        public string ClassName { get; set; } = null!;
        public string TeacherName { get; set; } = null!;
        public string StartTime { get; set; } = null!;
        public string EndTime { get; set; } = null!;
    }
}
