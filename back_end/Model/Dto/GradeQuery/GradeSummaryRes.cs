using Model.Dto.GradeQuery;

namespace Model.Dto.GradeQuery
{
    public class GradeSummaryRes
    {
        public string StudentId { get; set; } = null!;
        public string StudentName { get; set; } = null!;
        public List<GradeQueryRes> Grades { get; set; } = new();
        public int TotalCredits { get; set; }
        public int PassedCredits { get; set; }
        public double PassRate { get; set; }
        public double AverageGpa { get; set; } // 添加平均绩点字段
    }
}
