using Model.Dto.GradeQuery;

namespace Interface
{
    public interface IGradeQueryService
    {
        Task<List<GradeQueryRes>> GetGradesByStudentAsync(string studentId);
        Task<List<GradeQueryRes>> GetGradesByConditionAsync(GradeQueryReq req);
        Task<GradeSummaryRes> GetGradeSummaryAsync(string studentId);
        Task<Dictionary<string, List<GradeQueryRes>>> GetGradesBySemesterAsync(string studentId);
    }
}
