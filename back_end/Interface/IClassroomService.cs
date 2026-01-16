using Model.Dto.Classroom;

namespace Interface
{
    public interface IClassroomService
    {
        Task<List<ClassroomUsageRes>> GetClassroomUsageAsync(ClassroomQueryReq req);
        Task<List<ClassroomUsageRes>> GetCampusListAsync();
        Task<List<ClassroomUsageRes>> GetBuildingListAsync(string campusId);
        Task<List<ClassroomUsageRes>> GetTimeSlotListAsync();
        Task<ClassroomUsageRes?> GetClassroomInfoAsync(string classroomId);
    }
}
