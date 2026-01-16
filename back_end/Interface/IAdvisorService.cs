using Model.Dto.Advisor;

namespace Interface
{
    public interface IAdvisorService
    {
        Task<List<AdvisorQueryRes>> GetAdvisorListAsync(AdvisorQueryReq req);
        Task<AdvisorQueryRes?> GetAdvisorDetailAsync(string teacherId);
        Task<List<AdvisorQueryRes>> GetAdvisorByMajorAsync(string majorId);
        Task<List<AdvisorQueryRes>> GetAdvisorByStatusAsync(string status);
    }
}
