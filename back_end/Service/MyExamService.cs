using AutoMapper;
using Interface;
using Model.Dto.MyExam;
using Model.Entitys;
using Model.Other;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace Service
{
    // 内部专用 ResultHelper（不影响全局）
    internal static class MyExamResultHelper
    {
        public static ApiResult Success(object data)
        {
            return new ApiResult { IsSuccess = true, Result = data, Msg = string.Empty };
        }

        public static ApiResult Success(string message)
        {
            return new ApiResult { IsSuccess = true, Result = null, Msg = message };
        }

        public static ApiResult Error(string msg)
        {
            return new ApiResult { IsSuccess = false, Result = null, Msg = msg };
        }
    }

    public class MyExamService : IMyExamService
    {
        private readonly ISqlSugarClient _db;
        private readonly IMapper _mapper;
        private readonly ILogger<MyExamService> _logger;

        public MyExamService(ISqlSugarClient db, IMapper mapper, ILogger<MyExamService> logger)
        {
            _db = db;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<List<MyExamRes>> GetMyExams(string studentId)
        {
            try
            {
                _logger.LogInformation("GetMyExams start, studentId={StudentId}", studentId);

                // 第一步：查询学生选修的课程
                var studentCourses = await _db.Queryable<Takes>()
                    .Where(t => SqlFunc.Trim(t.StudentId) == studentId)
                    .Select(t => new { CourseId = SqlFunc.Trim(t.CourseId) })
                    .ToListAsync();

                _logger.LogInformation("学生选修课程数量: {Count}", studentCourses.Count);

                if (!studentCourses.Any())
                {
                    _logger.LogInformation("学生{StudentId}没有选修任何课程", studentId);
                    return new List<MyExamRes>();
                }

                var courseIds = studentCourses.Select(c => c.CourseId).ToList();
                _logger.LogInformation("课程ID列表: {CourseIds}", string.Join(", ", courseIds));

                // 第二步：查询这些课程的考试信息
                var exams = await _db.Queryable<Exams>()
                    .LeftJoin<Course>((e, c) => SqlFunc.Trim(e.CourseId) == SqlFunc.Trim(c.CourseId))
                    .Where((e, c) => courseIds.Contains(SqlFunc.Trim(e.CourseId)))
                    .Select((e, c) => new MyExamRes
                    {
                        ExamId = SqlFunc.Trim(e.ExamId),
                        CourseId = SqlFunc.Trim(e.CourseId),
                        CourseName = c.Name,
                        TimeSlotId = SqlFunc.Trim(e.TimeSlotId),
                        ClassroomId = SqlFunc.Trim(e.ClassroomId),
                        Semester = e.Semester,
                        Year = e.Year,
                        ExamDate = null, // 暂时不处理时间段信息
                        ExamTime = null  // 暂时不处理时间段信息
                    })
                    .ToListAsync();

                _logger.LogInformation("找到考试数量: {Count}", exams.Count);

                // 记录每个考试的详细信息
                foreach (var exam in exams)
                {
                    _logger.LogInformation("考试信息: ExamId={ExamId}, CourseId={CourseId}, CourseName={CourseName}, TimeSlotId={TimeSlotId}, ClassroomId={ClassroomId}",
                        exam.ExamId, exam.CourseId, exam.CourseName, exam.TimeSlotId, exam.ClassroomId);
                }

                _logger.LogInformation("GetMyExams end, studentId={StudentId}, examCount={Count}", studentId, exams.Count);
                return exams;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取学生考试列表失败, studentId={StudentId}", studentId);
                throw new Exception($"获取学生考试列表失败: {ex.Message}");
            }
        }
    }
}
