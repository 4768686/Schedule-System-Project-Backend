using AutoMapper;
using Interface;
using Model.Dto.MyInvigilate;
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
    internal static class InvigilateResultHelper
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

    public class MyInvigilateService : IMyInvigilateService
    {
        private readonly ISqlSugarClient _db;
        private readonly IMapper _mapper;
        private readonly ILogger<MyInvigilateService> _logger;

        public MyInvigilateService(ISqlSugarClient db, IMapper mapper, ILogger<MyInvigilateService> logger)
        {
            _db = db;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<List<InvigilateCourseRes>> GetInvigilateCourses(string teacherId)
        {
            try
            {
                _logger.LogInformation("GetInvigilateCourses start, teacherId={TeacherId}", teacherId);

                // 先查询TEACHES表中是否有该教师的记录（使用TRIM处理空格填充）
                var teachesCount = await _db.Queryable<Teaches>()
                    .Where(t => SqlFunc.Trim(t.TeacherId) == teacherId)
                    .CountAsync();
                _logger.LogInformation("TEACHES表中教师{TeacherId}的记录数: {Count}", teacherId, teachesCount);

                // 查询教师教授的课程
                var courses = await _db.Queryable<Teaches>()
                    .LeftJoin<Course>((t, c) => SqlFunc.Trim(t.CourseId) == SqlFunc.Trim(c.CourseId))
                    .Where((t, c) => SqlFunc.Trim(t.TeacherId) == teacherId)
                    .Select((t, c) => new InvigilateCourseRes
                    {
                        CourseId = SqlFunc.Trim(t.CourseId), // 去除空格
                        CourseName = c.Name,
                        ClassId = SqlFunc.Trim(t.ClassId), // 去除空格
                        Semester = 0, // 固定为第1学期
                        Year = 2025, // 固定为2025年
                        StudentCount = 50 // 固定50人
                    })
                    .ToListAsync();

                _logger.LogInformation("GetInvigilateCourses end, count={Count}", courses.Count);
                if (courses.Count == 0)
                {
                    _logger.LogWarning("教师{TeacherId}没有找到任何监考课程", teacherId);
                }
                return courses;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取监考课程列表失败, teacherId={TeacherId}", teacherId);
                throw new Exception($"获取监考课程列表失败: {ex.Message}");
            }
        }

        public async Task<ApiResult> GenerateSeatingChart(GenerateSeatingReq req)
        {
            try
            {
                _logger.LogInformation("GenerateSeatingChart start, CourseId={CourseId}, ClassId={ClassId}, Rows={Rows}, Columns={Columns}", 
                    req.CourseId, req.ClassId, req.Rows, req.Columns);

                // 验证座位数量是否足够
                var totalSeats = req.Rows * req.Columns;
                _logger.LogInformation("座位验证: 总座位={TotalSeats}, 学生数={StudentCount}", totalSeats, req.StudentCount);
                if (totalSeats < req.StudentCount)
                {
                    _logger.LogWarning("座位数量不足: 总座位={TotalSeats}, 需要={StudentCount}", totalSeats, req.StudentCount);
                    return InvigilateResultHelper.Error($"座位数量不足，当前设置{totalSeats}个座位，需要{req.StudentCount}个座位");
                }

                // 获取课程信息（使用TRIM处理空格填充）
                _logger.LogInformation("查询课程信息, CourseId={CourseId}", req.CourseId);
                var course = await _db.Queryable<Course>()
                    .Where(c => SqlFunc.Trim(c.CourseId) == req.CourseId)
                    .Select(c => new { CourseId = SqlFunc.Trim(c.CourseId), c.Name })
                    .FirstAsync();

                if (course == null)
                {
                    _logger.LogWarning("课程不存在, CourseId={CourseId}", req.CourseId);
                    return InvigilateResultHelper.Error("课程不存在");
                }
                _logger.LogInformation("找到课程: {CourseName} ({CourseId})", course.Name, course.CourseId);

                // 生成学生姓名列表
                var students = new List<string>();
                for (int i = 1; i <= req.StudentCount; i++)
                {
                    students.Add($"stu_{i.ToString("D2")}");
                }

                // 打乱学生顺序（随机分配）
                var random = new Random();
                for (int i = students.Count - 1; i > 0; i--)
                {
                    int j = random.Next(i + 1);
                    var temp = students[i];
                    students[i] = students[j];
                    students[j] = temp;
                }

                // 创建座位表二维数组
                var seats = new SeatInfoRes[req.Rows][];
                for (int i = 0; i < req.Rows; i++)
                {
                    seats[i] = new SeatInfoRes[req.Columns];
                }

                // 分配座位
                int studentIndex = 0;
                for (int row = 0; row < req.Rows; row++)
                {
                    for (int col = 0; col < req.Columns; col++)
                    {
                        if (studentIndex < req.StudentCount)
                        {
                            seats[row][col] = new SeatInfoRes
                            {
                                Row = row + 1,
                                Column = col + 1,
                                StudentName = students[studentIndex]
                            };
                            studentIndex++;
                        }
                        else
                        {
                            // 空座位
                            seats[row][col] = new SeatInfoRes
                            {
                                Row = row + 1,
                                Column = col + 1,
                                StudentName = ""
                            };
                        }
                    }
                }

                var seatingChart = new SeatingChartRes
                {
                    CourseId = req.CourseId,
                    CourseName = course.Name,
                    ClassId = req.ClassId,
                    Rows = req.Rows,
                    Columns = req.Columns,
                    TotalSeats = totalSeats,
                    StudentCount = req.StudentCount,
                    Seats = seats
                };

                _logger.LogInformation("GenerateSeatingChart end, success");
                return InvigilateResultHelper.Success(seatingChart);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "生成座位表失败, CourseId={CourseId}", req.CourseId);
                return InvigilateResultHelper.Error($"生成座位表失败: {ex.Message}");
            }
        }
    }
}
