using AutoMapper;
using Interface;
using Microsoft.Extensions.Logging;
using Model;
using Model.Dto.Login;
using Model.Dto.Qrcode;
using Model.Entitys;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class QrcodeService : IQrcodeService
    {
        private ISqlSugarClient _db { get; set; }
        private readonly ILogger<QrcodeService> _logger;

        public QrcodeService(IMapper mapper, ISqlSugarClient db, ILogger<QrcodeService> logger)
        {
            _db = db;
            _logger = logger;
        }

        public async Task<List<SignRes>> GetCheckedInStudents(SignReq req)
        {
            _logger.LogInformation("获取签到学生");
            var signStudent = await _db.Queryable<Sign>()
                .Where(p => p.SignId == req.SignId && p.ClassId == req.ClassId && p.CourseId == req.CourseId)
                .Select(p => new SignRes
                {
                    StudentId = p.StudentId,
                    StudentName = p.StudentName,
                    SignTime = p.SignTime

                })


                .ToListAsync();

            return signStudent;
        }

        public async Task<List<ClassList>> GetClassList(string TeacherId)
        {
            try
            {
                    var filteredResult = await _db.Queryable<Teaches, Class>((t, c) => new object[] {
                        JoinType.Left, t.ClassId == c.ClassId && t.CourseId == c.CourseId
                    })
                    .Where((t, c) => t.TeacherId == TeacherId) // 仅保留该教师的班级
                    .Select((t, c) => new ClassList
                    {
                        ClassId = c.ClassId,
                        CourseId = c.CourseId,
                        Name = c.Name
                    })
                    .ToListAsync();

                    // 过滤掉可能的null值（如果有未匹配的Class）
                    return filteredResult.Where(x => x.ClassId != null).ToList();
                

               
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取班级列表失败");
                return new List<ClassList>(); // 异常时返回空列表
            }
        }
        public async Task<bool> AddCheckedInStudent(Sign sign)
        {
            try
            {
                if (sign == null)
                {
                    _logger.LogWarning("传入的Sign对象为null，添加失败");
                    return false;
                }
                var result = await _db.Insertable(sign).ExecuteCommandAsync();
                var success = result > 0;
                _logger.LogInformation("添加签到记录：{0}，SignId: {1}, StudentId: {2}",
                    success ? "成功" : "失败", sign.SignId, sign.StudentId);
                return success;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "添加签到学生时发生异常");
                return false;
            }
        }
    }
}