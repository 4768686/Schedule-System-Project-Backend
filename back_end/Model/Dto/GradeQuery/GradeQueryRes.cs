namespace Model.Dto.GradeQuery
{
    public class GradeQueryRes
    {
        public string StudentId { get; set; } = null!;
        public string StudentName { get; set; } = null!;
        public string CourseId { get; set; } = null!;
        public string CourseName { get; set; } = null!;
        public string ClassId { get; set; } = null!;
        public string ClassName { get; set; } = null!;
        public string Grade { get; set; } = null!;
        public int Credits { get; set; }
        public string Year { get; set; } = null!;
        public string Semester { get; set; } = null!;
        public string State { get; set; } = null!;
    }
}
