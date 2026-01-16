using Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Model.Dto.Grade;
using Model.Other;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Config;
using WebAPI.Controllers;

namespace ScheduleSystemProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class GradeController : BaseController
    {
        private readonly IGradeService _gradeService;
        private readonly ILogger<GradeController> _logger;

        public GradeController(IGradeService gradeService, ILogger<GradeController> logger)
        {
            _gradeService = gradeService;
            _logger = logger;
        }

        /// <summary>
        /// 获取教师成绩登记课程列表
        /// </summary>
        /// <param name="teacherId"></param>
        /// <returns></returns>
        [HttpGet("courses/{teacherId}")]
        public async Task<ApiResult> GetGradeCourses(string teacherId)
        {
            try
            {
                if (string.IsNullOrEmpty(teacherId))
                {
                    return ResultHelper.Error("教师ID不能为空");
                }

                var courses = await _gradeService.GetGradeCourses(teacherId);
                _logger.LogInformation("[GradeController] GetGradeCourses done, teacherId={TeacherId}, resultCount={Count}", teacherId, courses?.Count ?? 0);
                return ResultHelper.Success(courses);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[GradeController] 获取成绩登记课程列表失败: {Message}", ex.Message);
                return ResultHelper.Error("获取成绩登记课程列表失败");
            }
        }

        /// <summary>
        /// 生成成绩登记Excel文件
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        [HttpPost("generate-excel")]
        public async Task<IActionResult> GenerateGradeExcel([FromBody] GenerateGradeExcelReq req)
        {
            try
            {
                _logger.LogInformation("Grade generate-excel start, CourseId={CourseId}, ClassId={ClassId}, Semester={Semester}, Year={Year}", 
                    req?.CourseId, req?.ClassId, req?.Semester, req?.Year);
                
                if (req == null)
                {
                    _logger.LogWarning("请求参数为空");
                    return BadRequest("请求参数为空");
                }
                
                if (!ModelState.IsValid)
                {
                    var errors = string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                    _logger.LogWarning("参数验证失败: {Errors}", errors);
                    return BadRequest($"参数验证失败: {errors}");
                }

                _logger.LogInformation("开始调用服务生成Excel, 参数: CourseId={CourseId}, ClassId={ClassId}, Semester={Semester}, Year={Year}", 
                    req.CourseId, req.ClassId, req.Semester, req.Year);
                    
                var excelData = await _gradeService.GenerateGradeExcel(req);
                
                _logger.LogInformation("服务返回数据长度: {Length} bytes", excelData?.Length ?? 0);
                
                if (excelData == null || excelData.Length == 0)
                {
                    _logger.LogWarning("生成的Excel数据为空");
                    return BadRequest("生成的Excel数据为空，可能该课程没有学生选课");
                }
                
                var fileName = $"成绩登记表_{req.CourseId}_{req.ClassId}_{DateTime.Now:yyyyMMdd}.csv";
                
                _logger.LogInformation("Grade generate-excel end, fileName={FileName}, dataSize={Size}", fileName, excelData.Length);
                return File(excelData, "text/csv", fileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "生成成绩Excel失败: {Message}", ex.Message);
                return BadRequest($"生成成绩Excel失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 上传成绩Excel文件
        /// </summary>
        /// <param name="req"></param>
        /// <param name="excelFile"></param>
        /// <returns></returns>
        [HttpPost("upload-excel")]
        public async Task<ApiResult> UploadGradeExcel([FromForm] UploadGradeExcelReq req, IFormFile? ExcelFile = null)
        {
            try
            {
                _logger.LogInformation("Grade upload-excel start, CourseId={CourseId}, ClassId={ClassId}, FileName={FileName}", 
                    req?.CourseId, req?.ClassId, ExcelFile?.FileName);
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("参数验证失败: {ModelState}", string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)));
                    return ResultHelper.Error("参数验证失败");
                }

                if (ExcelFile == null || ExcelFile.Length == 0)
                {
                    return ResultHelper.Error("请选择Excel文件");
                }

                // 验证文件类型
                var allowedExtensions = new[] { ".csv", ".xls", ".xlsx" };
                var fileExtension = Path.GetExtension(ExcelFile.FileName).ToLower();
                if (!allowedExtensions.Contains(fileExtension))
                {
                    return ResultHelper.Error("只支持CSV、XLS、XLSX格式的文件");
                }

                // 验证文件大小（限制5MB）
                if (ExcelFile.Length > 5 * 1024 * 1024)
                {
                    return ResultHelper.Error("文件大小不能超过5MB");
                }

                // 读取文件数据
                byte[] excelData;
                using (var stream = ExcelFile.OpenReadStream())
                {
                    excelData = new byte[ExcelFile.Length];
                    await stream.ReadAsync(excelData, 0, (int)ExcelFile.Length);
                }

                var result = await _gradeService.UploadGradeExcel(req, excelData);
                _logger.LogInformation("Grade upload-excel end");
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "上传成绩Excel失败");
                return ResultHelper.Error("上传成绩Excel失败");
            }
        }
    }
}
