// AllInfoService.cs
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Interface;
using Microsoft.Extensions.Logging;
using Model.Dto.AllInfo;
using Model.Entitys;
using Model.Other;
using SqlSugar;

namespace Service
{
    public class AllInfoService : IAllInfoService
    {
        private readonly ISqlSugarClient _db;
        private readonly ILogger<AllInfoService> _logger;

        public AllInfoService(ISqlSugarClient db, ILogger<AllInfoService> logger)
        {
            _db = db;
            _logger = logger;
        }

        public async Task<(List<AllInfoRes>, int)> GetUserList(string? name, string? majorName,
            string? gender, List<int>? userTypes, int pageIndex = 1, int pageSize = 10)
        {
            _logger.LogInformation("获取用户列表 - 参数: Name={Name}, MajorName={MajorName}, Gender={Gender}, UserTypes={UserTypes}, PageIndex={PageIndex}, PageSize={PageSize}",
                name, majorName, gender, userTypes != null ? string.Join(",", userTypes) : "null", pageIndex, pageSize);

            try
            {
                // 分别执行查询，然后在内存中合并，避免Union参数绑定问题
                var studentList = await GetStudentList(name, majorName, gender);
                var teacherList = await GetTeacherList(name, majorName, gender);
                var adminList = await GetAdminList(name);

                // 合并结果
                var allUsers = studentList.Concat(teacherList).Concat(adminList).ToList();

                // 应用用户类型筛选 - 支持多选
                if (userTypes != null && userTypes.Any())
                {
                    allUsers = allUsers.Where(u => userTypes.Contains(u.UserType)).ToList();
                }

                // 应用其他筛选条件（如姓名、专业等）
                if (!string.IsNullOrEmpty(name))
                {
                    allUsers = allUsers.Where(u =>
                        u.Name != null && u.Name.ToUpper().Contains(name.ToUpper())).ToList();
                }

                if (!string.IsNullOrEmpty(majorName))
                {
                    allUsers = allUsers.Where(u =>
                        u.MajorName != null && u.MajorName.ToUpper().Contains(majorName.ToUpper())).ToList();
                }

                if (!string.IsNullOrEmpty(gender))
                {
                    allUsers = allUsers.Where(u =>
                        u.Gender != null && u.Gender.ToUpper() == gender.ToUpper()).ToList();
                }

                // 获取总数
                var total = allUsers.Count;

                // 分页获取数据
                var list = allUsers
                    .Skip((pageIndex - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                _logger.LogInformation("成功获取用户列表，数量: {Count}, 总数: {Total}", list.Count, total);
                return (list, total);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取用户列表失败");
                throw;
            }
        }

        // 分别获取不同类型用户的辅助方法
        private async Task<List<AllInfoRes>> GetStudentList(string? name, string? majorName, string? gender)
        {
            return await _db.Queryable<StudentInfo>()
                 .AS<StudentInfo>("STUDENT")
                .LeftJoin<MajorInfo>((s, m) => s.MajorId == m.MajorId)
                 .AS<MajorInfo>("MAJOR")
                .WhereIF(!string.IsNullOrEmpty(name), (s, m) =>
                    SqlFunc.ToUpper(SqlFunc.Trim(s.StudentName)).Contains(SqlFunc.ToUpper(SqlFunc.Trim(name))))
                .WhereIF(!string.IsNullOrEmpty(majorName), (s, m) =>
                    SqlFunc.ToUpper(SqlFunc.Trim(m.MajorName)).Contains(SqlFunc.ToUpper(SqlFunc.Trim(majorName))))
                .WhereIF(!string.IsNullOrEmpty(gender), (s, m) =>
                    SqlFunc.ToUpper(SqlFunc.Trim(s.StudentSex)) == SqlFunc.ToUpper(SqlFunc.Trim(gender)))
                .Select((s, m) => new AllInfoRes
                {
                    Id = s.StudentId,
                    Name = s.StudentName,
                    Gender = s.StudentSex,
                    MajorId = s.MajorId,
                    MajorName = m.MajorName,
                    Email = s.Email,
                    Phone = s.Telephone,
                    UserType = 1,
                    TypeDetail = s.StartYear.HasValue && s.EndYear.HasValue ?
                        (s.EndYear.Value - s.StartYear.Value == 4 ? "本科生" :
                         s.EndYear.Value - s.StartYear.Value == 3 ? "研究生" :
                         s.EndYear.Value - s.StartYear.Value == 2 ? "专科生" : "其他") : "未知"
                })
                .ToListAsync();
        }

        private async Task<List<AllInfoRes>> GetTeacherList(string? name, string? majorName, string? gender)
        {
            return await _db.Queryable<TeacherInfo>()
                .AS<TeacherInfo>("TEACHER")
                .LeftJoin<MajorInfo>((t, m) => t.MajorId == m.MajorId)
                .AS<MajorInfo>("MAJOR")
                .WhereIF(!string.IsNullOrEmpty(name), (t, m) =>
                    SqlFunc.ToUpper(SqlFunc.Trim(t.TeacherName)).Contains(SqlFunc.ToUpper(SqlFunc.Trim(name))))
                .WhereIF(!string.IsNullOrEmpty(majorName), (t, m) =>
                    SqlFunc.ToUpper(SqlFunc.Trim(m.MajorName)).Contains(SqlFunc.ToUpper(SqlFunc.Trim(majorName))))
                .WhereIF(!string.IsNullOrEmpty(gender), (t, m) =>
                    SqlFunc.ToUpper(SqlFunc.Trim(t.TeacherSex)) == SqlFunc.ToUpper(SqlFunc.Trim(gender)))
                .Select((t, m) => new AllInfoRes
                {
                    Id = t.TeacherId,
                    Name = t.TeacherName,
                    Gender = t.TeacherSex,
                    MajorId = t.MajorId,
                    MajorName = m.MajorName,
                    Email = t.Email,
                    Phone = t.Telephone,
                    UserType = 2,
                    TypeDetail = t.TeacherLevel
                })
                .ToListAsync();
        }

        private async Task<List<AllInfoRes>> GetAdminList(string? name)
        {
            return await _db.Queryable<AdministratiorInfo>()
                .AS<AdministratiorInfo>("USERS")
                .WhereIF(!string.IsNullOrEmpty(name), a =>
                    SqlFunc.ToUpper(SqlFunc.Trim(a.AdministratiorName)).Contains(SqlFunc.ToUpper(SqlFunc.Trim(name))))
                .Where(a => a.Admtype == 0 || a.Admtype == 1)
                .Select(a => new AllInfoRes
                {
                    Id = a.AdministratiorId,
                    Name = a.AdministratiorName,
                    Gender = "",
                    MajorId = "",
                    MajorName = "",
                    Email = a.Email,
                    Phone = "",
                    UserType = 3,
                    TypeDetail = a.Nickname
                })
                .ToListAsync();
        }
        #region 辅助方法
        // 这个方法现在只在内存中使用，不在SQL查询中使用
        private string CalculateStudentType(int? startYear, int? endYear)
        {
            if (!startYear.HasValue || !endYear.HasValue)
                return "未知";

            int studyYears = endYear.Value - startYear.Value;
            return studyYears switch
            {
                4 => "本科生",
                3 => "研究生",
                2 => "专科生",
                _ => "其他"
            };
        }

        #endregion
    }
}