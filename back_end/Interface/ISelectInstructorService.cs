using Microsoft.VisualBasic;
using Model.Dto.InstructorSelection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface
{
    public interface ISelectInstructorService
    {
        Task<List<InstructorSelectionRoundDto>> GetAvailableInstructorSelections(string studentId);
        Task<bool> WithdrawInstructor(string studentId);
        Task<InformationDto> GetInstructorSelectionById(string selectionId);

        Task<bool> SaveInstructorSelection(string studentId);
        Task<bool> SelectInstructor(string studentId, string teacherId);
        Task<List<InstructorInfoDto>> GetAllInstructors(string studentId);

    }
}
