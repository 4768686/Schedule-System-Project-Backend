using Model.Dto;
using Model.Dto.SemesterCourse;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Service
{
    public interface ISemesterCourseService
    {
        Task<List<ScheduleItemDto>> GetStudentScheduleAsync(string studentId, string year, string semester);
        Task<List<CourseInfoDto>> GetStudentCoursesAsync(string studentId, string year, string semester);
    }
}