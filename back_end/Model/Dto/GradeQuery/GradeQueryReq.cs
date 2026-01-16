namespace Model.Dto.GradeQuery
{
    public class GradeQueryReq
    {
        public string? StudentId { get; set; }
        public string? StudentName { get; set; }
        public string? CourseName { get; set; }
        public string? Grade { get; set; }
        public int? Year { get; set; }
        public string? Semester { get; set; }
    }
}

