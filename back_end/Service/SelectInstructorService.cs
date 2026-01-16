using Interface;
using Microsoft.Extensions.Logging;
using Model.Dto.InstructorSelection;
using Model.Dto.Relation;
using Model.Dto.SelectCourse;
using Model.Dto.Selection;
using Model.Entitys;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Service
{
    public class SelectInstructorService : ISelectInstructorService
    {
        private readonly ISqlSugarClient _db;
        private readonly ILogger<SelectCourseService> _logger;

        public SelectInstructorService(ISqlSugarClient db, ILogger<SelectCourseService> logger)
        {
            _db = db;
            _logger = logger;
        }

        public async Task<List<InstructorSelectionRoundDto>> GetAvailableInstructorSelections(string studentId)
        {
            return await _db.Queryable<InstructorSelection>()
                .Select(ins => new InstructorSelectionRoundDto
                {
                    SelectionId = ins.SelectionId,
                    Information = ins.Information,
                    BeginTime = ins.BeginTime,
                    EndTime = ins.EndTime,
                    IsActive = true
                })
                .ToListAsync();
        }

        public async Task<List<InstructorInfoDto>> GetAllInstructors(string studentId)
        {
            var currentSelection = await _db.Queryable<IsStudent>()
                .Where(s => s.StudentId == studentId)
                .FirstAsync();

            var currentInstructorId = currentSelection?.InstructorId ?? string.Empty;
            var currentStatus = currentSelection?.Status ?? string.Empty;

            return await _db.Queryable<IsTeacher>()
                .InnerJoin<Teacher>((it, t) => it.TeacherId == t.TeacherId)
                .LeftJoin<Major>((it, t, m) => t.MajorId == m.MajorId)
                .Select((it, t, m) => new InstructorInfoDto
                {
                    SelectionId = it.SelectionId,
                    TeacherId = t.TeacherId,
                    TeacherName = t.TeacherName,
                    MajorName = m.Name,
                    Email = t.Email,
                    Telephone = t.Telephone,
                    Capacity = it.Capacity ?? 0,
                    SelectedCount = SqlFunc.Subqueryable<IsStudent>()
                        .Where(s => s.InstructorId == t.TeacherId && s.Status == "C")
                        .Count(),
                    Status = !string.IsNullOrEmpty(currentInstructorId) && currentInstructorId == t.TeacherId
                             ? currentStatus
                             : "N"
                })
                .ToListAsync();
        }

        public async Task<bool> SelectInstructor(string studentId, string teacherId)
        {
            var teacherInfo = await _db.Queryable<IsTeacher>()
                .Where(it => it.TeacherId == teacherId)
                .FirstAsync();

            if (teacherInfo == null) return false;

            var currentCount = await _db.Queryable<IsStudent>()
                .Where(s => s.InstructorId == teacherId && s.Status == "C")
                .CountAsync();

            if (currentCount >= teacherInfo.Capacity)
                throw new Exception("该导师已满，请选择其他导师");

            var exists = await _db.Queryable<IsStudent>()
                .Where(s => s.StudentId == studentId)
                .AnyAsync();

            if (exists)
            {
                return await _db.Updateable<IsStudent>()
                    .SetColumns(s => new IsStudent { InstructorId = teacherId, Status = "P" })
                    .Where(s => s.StudentId == studentId)
                    .ExecuteCommandAsync() > 0;
            }
            else
            {
                return await _db.Insertable(new IsStudent
                {
                    StudentId = studentId,
                    InstructorId = teacherId,
                    Status = "P"
                }).ExecuteCommandAsync() > 0;
            }
        }

        public async Task<bool> SaveInstructorSelection(string studentId)
        {
            var selection = await _db.Queryable<IsStudent>()
                .Where(s => s.StudentId == studentId && s.Status == "P")
                .FirstAsync();

            if (selection == null) return false;

            var teacherInfo = await _db.Queryable<IsTeacher>()
                .Where(it => it.TeacherId == selection.InstructorId)
                .FirstAsync();

            if (teacherInfo == null) return false;

            var currentCount = await _db.Queryable<IsStudent>()
                .Where(s => s.InstructorId == selection.InstructorId && s.Status == "C")
                .CountAsync();

            if (currentCount >= teacherInfo.Capacity)
            {
                await _db.Deleteable<IsStudent>().Where(s => s.StudentId == studentId).ExecuteCommandAsync();
                throw new Exception($"导师 {selection.InstructorId} 已满，请重新选择");
            }

            return await _db.Updateable<IsStudent>()
                .SetColumns(s => s.Status == "C")
                .Where(s => s.StudentId == studentId)
                .ExecuteCommandAsync() > 0;
        }

        public async Task<bool> WithdrawInstructor(string studentId)
        {
            return await _db.Deleteable<IsStudent>()
                .Where(s => s.StudentId == studentId)
                .ExecuteCommandAsync() > 0;
        }

        public async Task<InformationDto> GetInstructorSelectionById(string selectionId)
        {
            return await _db.Queryable<InstructorSelection>()
                .Where(s => s.SelectionId == selectionId)
                .Select((s) => new InformationDto
                {
                    SelectionId = s.SelectionId,
                    SelectionName = s.Information
                })
                .FirstAsync();
        }
    }
}