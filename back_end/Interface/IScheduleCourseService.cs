using System.Collections.Generic;
using System.Threading.Tasks;
using Model.Dto.ScheduleCourse;

namespace ScheduleCourseService.Interfaces
{
    public interface IScheduleCourseService
    {
        Task<List<ScheduleCourseDto>> GetAllCoursesAsync();
        Task<List<ScheduleCourseDto>> ScheduleCoursesAsync(string year, string semester, List<string> constraints);
    }
}
