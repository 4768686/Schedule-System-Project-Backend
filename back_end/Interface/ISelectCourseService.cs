using Model.Dto.SelectCourse;
using Model.Dto.Selection;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Interface
{
    public interface ISelectCourseService
    {
        Task<List<SelectionRoundDto>> GetAvailableSelectionRounds(string studentId);
        Task<List<SelectCourseDto>> GetStudentCourses(string studentId, string selectionId = null);
        Task<List<SelectCourseDto>> GetAvailableCourses(string studentId, string selectionId);
        Task<List<ClassInfoDto>> GetClassesByCourse(string courseId, string studentId);
        Task<bool> AddCourse(string studentId, string courseId, string selectionId);
        Task<bool> SelectClass(string studentId, string courseId, string classId);
        Task<bool> RemoveCourse(string studentId, string courseId);
        Task<bool> SaveCourses(string studentId);


    }
}