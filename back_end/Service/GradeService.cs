using AutoMapper;
using Interface;
using Model.Dto.Grade;
using Model.Entitys;
using Model.Other;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using System.Text;

namespace Service
{
    // 内部专用 ResultHelper（不影响全局）
    internal static class GradeResultHelper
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

    public class GradeService : IGradeService
    {
        private readonly ISqlSugarClient _db;
        private readonly IMapper _mapper;
        private readonly ILogger<GradeService> _logger;

        public GradeService(ISqlSugarClient db, IMapper mapper, ILogger<GradeService> logger)
        {
            _db = db;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<List<GradeCourseRes>> GetGradeCourses(string teacherId)
        {
            try
            {
                _logger.LogInformation("GetGradeCourses start, teacherId={TeacherId}", teacherId);

                // 查询教师教授的课程
                var courses = await _db.Queryable<Teaches>()
                    .LeftJoin<Course>((t, c) => SqlFunc.Trim(t.CourseId) == SqlFunc.Trim(c.CourseId))
                    .Where((t, c) => SqlFunc.Trim(t.TeacherId) == teacherId)
                    .Select((t, c) => new 
                    {
                        CourseId = SqlFunc.Trim(t.CourseId),
                        CourseName = c.Name,
                        ClassId = SqlFunc.Trim(t.ClassId),
                        Semester = 0, // 固定值
                        Year = 2025   // 固定值
                    })
                    .ToListAsync();

                var result = new List<GradeCourseRes>();
                
                foreach (var course in courses)
                {
                    // 查询选课学生数量
                    var studentCount = await _db.Queryable<Takes>()
                        .Where(t => SqlFunc.Trim(t.CourseId) == course.CourseId 
                                   && SqlFunc.Trim(t.ClassId) == course.ClassId
                                   && t.Semester == course.Semester
                                   && t.Year == course.Year)
                        .CountAsync();

                    result.Add(new GradeCourseRes
                    {
                        CourseId = course.CourseId,
                        CourseName = course.CourseName,
                        ClassId = course.ClassId,
                        Semester = course.Semester,
                        Year = course.Year,
                        StudentCount = studentCount
                    });
                }

                _logger.LogInformation("GetGradeCourses end, count={Count}", result.Count);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取成绩登记课程列表失败, teacherId={TeacherId}", teacherId);
                throw new Exception($"获取成绩登记课程列表失败: {ex.Message}");
            }
        }

        public async Task<byte[]> GenerateGradeExcel(GenerateGradeExcelReq req)
        {
            try
            {
                _logger.LogInformation("GenerateGradeExcel start, CourseId={CourseId}, ClassId={ClassId}, Semester={Semester}, Year={Year}", 
                    req.CourseId, req.ClassId, req.Semester, req.Year);

                // 先检查TAKES表中是否有任何数据
                var allTakesCount = await _db.Queryable<Takes>().CountAsync();
                _logger.LogInformation("TAKES表总记录数: {Count}", allTakesCount);

                // 检查具体条件的匹配情况
                _logger.LogInformation("开始分步查询TAKES表...");
                
                // 步骤1：只按CourseId查询
                var byCourseId = await _db.Queryable<Takes>()
                    .Where(t => SqlFunc.Trim(t.CourseId) == req.CourseId)
                    .CountAsync();
                _logger.LogInformation("按CourseId={CourseId}查询到{Count}条记录", req.CourseId, byCourseId);

                // 步骤2：按CourseId + ClassId查询
                var byCourseAndClass = await _db.Queryable<Takes>()
                    .Where(t => SqlFunc.Trim(t.CourseId) == req.CourseId 
                               && SqlFunc.Trim(t.ClassId) == req.ClassId)
                    .CountAsync();
                _logger.LogInformation("按CourseId={CourseId} + ClassId={ClassId}查询到{Count}条记录", req.CourseId, req.ClassId, byCourseAndClass);

                // 步骤3：按CourseId + ClassId + Semester查询
                var withSemester = await _db.Queryable<Takes>()
                    .Where(t => SqlFunc.Trim(t.CourseId) == req.CourseId 
                               && SqlFunc.Trim(t.ClassId) == req.ClassId
                               && t.Semester == req.Semester)
                    .CountAsync();
                _logger.LogInformation("按CourseId={CourseId} + ClassId={ClassId} + Semester={Semester}查询到{Count}条记录", 
                    req.CourseId, req.ClassId, req.Semester, withSemester);

                // 步骤4：完整条件查询
                var students = await _db.Queryable<Takes>()
                    .Where(t => SqlFunc.Trim(t.CourseId) == req.CourseId 
                               && SqlFunc.Trim(t.ClassId) == req.ClassId
                               && t.Semester == req.Semester
                               && t.Year == req.Year)
                    .Select(t => new { StudentId = SqlFunc.Trim(t.StudentId) })
                    .ToListAsync();

                _logger.LogInformation("最终查询结果: {Count}条学生记录", students.Count);

                // 如果没有学生，查看TAKES表中的实际数据样本
                if (students.Count == 0)
                {
                    var sampleData = await _db.Queryable<Takes>()
                        .Take(5)
                        .Select(t => new { 
                            CourseId = SqlFunc.Trim(t.CourseId), 
                            ClassId = SqlFunc.Trim(t.ClassId),
                            Semester = t.Semester,
                            Year = t.Year,
                            StudentId = SqlFunc.Trim(t.StudentId)
                        })
                        .ToListAsync();
                    
                    _logger.LogInformation("TAKES表前5条记录样本: {@SampleData}", sampleData);
                }

                // 生成简单的CSV格式Excel文件
                var csvContent = new StringBuilder();
                csvContent.AppendLine("学生ID,成绩(0-100数字或等级)"); // 表头

                foreach (var student in students)
                {
                    csvContent.AppendLine($"{student.StudentId},"); // 成绩列留空，等待填入数字或等级
                }

                var bytes = Encoding.UTF8.GetBytes(csvContent.ToString());
                _logger.LogInformation("GenerateGradeExcel end, studentCount={Count}, csvSize={Size} bytes", students.Count, bytes.Length);
                return bytes;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "生成成绩Excel失败, CourseId={CourseId}", req.CourseId);
                throw new Exception($"生成成绩Excel失败: {ex.Message}");
            }
        }

        public async Task<ApiResult> UploadGradeExcel(UploadGradeExcelReq req, byte[] excelData)
        {
            try
            {
                _logger.LogInformation("UploadGradeExcel start, CourseId={CourseId}, ClassId={ClassId}", req.CourseId, req.ClassId);

                // 解析CSV格式的Excel文件 - 使用UTF-8编码（避免编码问题）
                var csvContent = Encoding.UTF8.GetString(excelData);
                _logger.LogInformation("使用UTF-8编码解析CSV文件");
                
                _logger.LogInformation("CSV文件内容: {Content}", csvContent);
                
                var lines = csvContent.Split('\n', StringSplitOptions.RemoveEmptyEntries);
                _logger.LogInformation("解析出{Count}行数据", lines.Length);
                
                for (int idx = 0; idx < lines.Length && idx < 3; idx++)
                {
                    _logger.LogInformation("第{Index}行内容: '{Content}'", idx + 1, lines[idx]);
                }
                
                if (lines.Length <= 1)
                {
                    return GradeResultHelper.Error("Excel文件格式错误或没有数据");
                }

                var successCount = 0;
                var failureCount = 0;
                var failureDetails = new List<string>();

                // 批量处理开始前禁用触发器
                bool triggerDisabled = false;
                try
                {
                    await _db.Ado.ExecuteCommandAsync("ALTER TRIGGER SCHEDULE.CREDITS_GPA_EARNED DISABLE");
                    triggerDisabled = true;
                    _logger.LogInformation("已禁用触发器 CREDITS_GPA_EARNED，开始批量更新成绩");
                }
                catch (Exception triggerEx)
                {
                    _logger.LogWarning("禁用触发器失败，但继续执行更新: {Message}", triggerEx.Message);
                }

                // 跳过表头，从第二行开始处理
                for (int i = 1; i < lines.Length; i++)
                {
                    var line = lines[i].Trim();
                    _logger.LogInformation("处理第{LineNo}行原始内容: '{Line}'", i + 1, line);
                    
                    if (string.IsNullOrEmpty(line)) continue;

                    var parts = line.Split(',');
                    _logger.LogInformation("第{LineNo}行分割后: parts.Length={Length}, parts=[{Parts}]", 
                        i + 1, parts.Length, string.Join("|", parts));
                    
                    if (parts.Length < 2)
                    {
                        failureCount++;
                        failureDetails.Add($"第{i + 1}行格式错误");
                        continue;
                    }

                    var studentId = parts[0].Trim();
                    var grade = parts[1].Trim();
                    
                    _logger.LogInformation("第{LineNo}行解析结果: StudentId='{StudentId}', Grade='{Grade}'", 
                        i + 1, studentId, grade);

                    if (string.IsNullOrEmpty(studentId))
                    {
                        failureCount++;
                        failureDetails.Add($"第{i + 1}行学生ID为空");
                        continue;
                    }

                    if (string.IsNullOrEmpty(grade))
                    {
                        failureCount++;
                        failureDetails.Add($"第{i + 1}行成绩为空");
                        continue;
                    }
                    
                    // 将数字成绩转换为等级制成绩
                    string gradeLevel = ConvertScoreToGrade(grade, out string errorMsg);
                    if (gradeLevel == null)
                    {
                        failureCount++;
                        failureDetails.Add($"第{i + 1}行成绩格式错误：'{grade}'，{errorMsg}");
                        _logger.LogWarning("第{LineNo}行成绩格式错误: '{Grade}' - {Error}", i + 1, grade, errorMsg);
                        continue;
                    }
                    
                    _logger.LogInformation("第{LineNo}行成绩转换: '{OriginalGrade}' → '{ConvertedGrade}'", i + 1, grade, gradeLevel);

                    try
                    {
                        // 更新成绩到数据库（使用转换后的等级）
                        var updateCount = await _db.Updateable<Takes>()
                            .SetColumns(t => t.Grade == gradeLevel)
                            .Where(t => SqlFunc.Trim(t.StudentId) == studentId 
                                       && SqlFunc.Trim(t.CourseId) == req.CourseId
                                       && SqlFunc.Trim(t.ClassId) == req.ClassId
                                       && t.Semester == req.Semester 
                                       && t.Year == req.Year)
                            .ExecuteCommandAsync();

                        if (updateCount > 0)
                        {
                            successCount++;
                            _logger.LogInformation("更新学生成绩成功: {StudentId} = {OriginalGrade} → {ConvertedGrade}", studentId, grade, gradeLevel);
                        }
                        else
                        {
                            failureCount++;
                            failureDetails.Add($"学生{studentId}不在选课列表中");
                        }
                    }
                    catch (Exception ex)
                    {
                        failureCount++;
                        failureDetails.Add($"学生{studentId}更新失败: {ex.Message}");
                        _logger.LogError(ex, "更新学生成绩失败: {StudentId}", studentId);
                    }
                }

                // 批量处理结束后重新启用触发器
                if (triggerDisabled)
                {
                    try
                    {
                        await _db.Ado.ExecuteCommandAsync("ALTER TRIGGER SCHEDULE.CREDITS_GPA_EARNED ENABLE");
                        _logger.LogInformation("已重新启用触发器 CREDITS_GPA_EARNED，批量更新完成");
                    }
                    catch (Exception triggerEx)
                    {
                        _logger.LogError(triggerEx, "重新启用触发器失败");
                    }
                }

                var result = new UploadGradeRes
                {
                    SuccessCount = successCount,
                    FailureCount = failureCount,
                    FailureDetails = failureDetails.ToArray(),
                    Summary = $"成功更新{successCount}条记录，失败{failureCount}条记录"
                };

                _logger.LogInformation("UploadGradeExcel end, success={Success}, failure={Failure}", successCount, failureCount);
                return GradeResultHelper.Success(result);
            }
            catch (Exception ex)
            {
                // 确保异常情况下也重新启用触发器
                try
                {
                    await _db.Ado.ExecuteCommandAsync("ALTER TRIGGER SCHEDULE.CREDITS_GPA_EARNED ENABLE");
                    _logger.LogInformation("异常处理中已重新启用触发器 CREDITS_GPA_EARNED");
                }
                catch (Exception triggerEx)
                {
                    _logger.LogError(triggerEx, "异常处理中重新启用触发器失败");
                }
                
                _logger.LogError(ex, "上传成绩Excel失败, CourseId={CourseId}", req.CourseId);
                return GradeResultHelper.Error($"上传成绩Excel失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 将数字成绩转换为等级制成绩
        /// </summary>
        /// <param name="scoreStr">成绩字符串（可以是数字或已有的等级）</param>
        /// <param name="errorMsg">错误信息</param>
        /// <returns>等级制成绩，失败时返回null</returns>
        private string ConvertScoreToGrade(string scoreStr, out string errorMsg)
        {
            errorMsg = null;
            
            if (string.IsNullOrWhiteSpace(scoreStr))
            {
                errorMsg = "成绩不能为空";
                return null;
            }
            
            var trimmedScore = scoreStr.Trim();
            
            // 如果已经是等级制成绩，直接验证并返回
            var validGrades = new[] { "优", "良", "中", "及格", "不及格" };
            if (validGrades.Contains(trimmedScore))
            {
                return trimmedScore;
            }
            
            // 尝试解析为数字成绩
            if (double.TryParse(trimmedScore, out double score))
            {
                // 验证成绩范围
                if (score < 0 || score > 100)
                {
                    errorMsg = "数字成绩必须在0-100之间";
                    return null;
                }
                
                // 转换为等级制
                if (score >= 90)
                    return "优";
                else if (score >= 80)
                    return "良";
                else if (score >= 70)
                    return "中";
                else if (score >= 60)
                    return "及格";
                else
                    return "不及格";
            }
            
            errorMsg = "成绩格式错误，请输入0-100的数字或等级（优、良、中、及格、不及格）";
            return null;
        }
    }
}
