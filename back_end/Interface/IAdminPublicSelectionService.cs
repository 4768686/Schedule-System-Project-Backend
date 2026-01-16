using Model.Dto.AdminPublish;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface
{
    public interface IAdminPublicSelectionService
    {
        Task<List<AdminPublicSelectionDto>> GetAllSelectionsAsync();
        Task<AdminPublicSelectionDto> GetSelectionByIdAsync(string selectionId);
        Task<bool> CreateSelectionAsync(CreateSelectionDto dto);
        Task<bool> UpdateSelectionAsync(UpdateSelectionDto dto);
        Task<bool> DeleteSelectionAsync(string selectionId);
        Task<bool> AddCoursesToSelectionAsync(string selectionId, List<string> courseIds);
        Task<bool> RemoveCoursesFromSelectionAsync(string selectionId, List<string> courseIds);
        Task<bool> AddMajorsToSelectionAsync(string selectionId, List<string> majorIds);
        Task<bool> RemoveMajorsFromSelectionAsync(string selectionId, List<string> majorIds);
        Task<bool> IsSelectionTimeValidAsync(DateTime beginTime, DateTime endTime, string? excludeSelectionId = null);
        // 新增方法：处理选课结果
        Task<bool> ProcessSelectionResultAsync(string selectionId, bool forceProcess = false);
        Task<List<SelectionCourseDto>> GetAllCoursesAsync();
        Task<List<SelectionMajorDto>> GetAllMajorsAsync();
        Task<List<string>> GetAllCourseIdsAsync();
        Task<List<string>> GetAllMajorIdsAsync();
    }
}
