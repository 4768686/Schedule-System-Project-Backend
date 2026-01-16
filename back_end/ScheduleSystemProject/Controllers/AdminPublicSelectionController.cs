using Interface;
using Microsoft.AspNetCore.Mvc;
using Model.Dto.AdminPublish;
using Model.Other;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Config;

namespace WebAPI.Controllers
{
    [Route("api/admin/selection")]
    [ApiController]
    public class AdminPublicSelectionController : BaseController
    {
        private readonly IAdminPublicSelectionService _adminPublicSelectionService;

        public AdminPublicSelectionController(IAdminPublicSelectionService adminPublicSelectionService)
        {
            _adminPublicSelectionService = adminPublicSelectionService;
        }

        /// <summary>
        /// 获取所有选课时间段
        /// </summary>
        [HttpGet("all")]
        public async Task<ApiResult> GetAllSelections()
        {
            try
            {
                var selections = await _adminPublicSelectionService.GetAllSelectionsAsync();
                return ResultHelper.Success(selections);
            }
            catch (Exception ex)
            {
                return ResultHelper.Error($"获取选课时间段失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 获取选课时间段详情
        /// </summary>
        [HttpGet("{selectionId}")]
        public async Task<ApiResult> GetSelectionById(string selectionId)
        {
            try
            {
                var selection = await _adminPublicSelectionService.GetSelectionByIdAsync(selectionId);
                return ResultHelper.Success(selection);
            }
            catch (Exception ex)
            {
                return ResultHelper.Error($"获取选课时间段详情失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 创建选课时间段
        /// </summary>
        [HttpPost("create")]
        public async Task<ApiResult> CreateSelection([FromBody] CreateSelectionDto dto)
        {
            try
            {
                // 移除时间重叠验证，允许时间段重叠
                if (dto.BeginTime >= dto.EndTime)
                    return ResultHelper.Error("开始时间必须早于结束时间");

                var result = await _adminPublicSelectionService.CreateSelectionAsync(dto);
                return result
                    ? ResultHelper.Success("选课时间段创建成功")
                    : ResultHelper.Error("选课时间段创建失败");
            }
            catch (Exception ex)
            {
                return ResultHelper.Error($"创建选课时间段失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 更新选课时间段
        /// </summary>
        [HttpPut("update")]
        public async Task<ApiResult> UpdateSelection([FromBody] UpdateSelectionDto dto)
        {
            try
            {
                // 只验证开始时间早于结束时间
                if (dto.BeginTime.HasValue && dto.EndTime.HasValue && dto.BeginTime.Value >= dto.EndTime.Value)
                    return ResultHelper.Error("开始时间必须早于结束时间");

                var result = await _adminPublicSelectionService.UpdateSelectionAsync(dto);
                return result
                    ? ResultHelper.Success("选课时间段更新成功")
                    : ResultHelper.Error("选课时间段更新失败");
            }
            catch (Exception ex)
            {
                return ResultHelper.Error($"更新选课时间段失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 删除选课时间段
        /// </summary>
        [HttpDelete("delete/{selectionId}")]
        public async Task<ApiResult> DeleteSelection(string selectionId)
        {
            try
            {
                var result = await _adminPublicSelectionService.DeleteSelectionAsync(selectionId);
                return result
                    ? ResultHelper.Success("选课时间段删除成功")
                    : ResultHelper.Error("选课时间段删除失败");
            }
            catch (Exception ex)
            {
                return ResultHelper.Error($"删除选课时间段失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 为选课时间段添加课程
        /// </summary>
        [HttpPost("{selectionId}/courses/add")]
        public async Task<ApiResult> AddCoursesToSelection(string selectionId, [FromBody] List<string> courseIds)
        {
            try
            {
                var result = await _adminPublicSelectionService.AddCoursesToSelectionAsync(selectionId, courseIds);
                return result
                    ? ResultHelper.Success("课程添加成功")
                    : ResultHelper.Error("课程添加失败");
            }
            catch (Exception ex)
            {
                return ResultHelper.Error($"添加课程失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 从选课时间段移除课程
        /// </summary>
        [HttpPost("{selectionId}/courses/remove")]
        public async Task<ApiResult> RemoveCoursesFromSelection(string selectionId, [FromBody] List<string> courseIds)
        {
            try
            {
                var result = await _adminPublicSelectionService.RemoveCoursesFromSelectionAsync(selectionId, courseIds);
                return result
                    ? ResultHelper.Success("课程移除成功")
                    : ResultHelper.Error("课程移除失败");
            }
            catch (Exception ex)
            {
                return ResultHelper.Error($"移除课程失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 为选课时间段添加专业
        /// </summary>
        [HttpPost("{selectionId}/majors/add")]
        public async Task<ApiResult> AddMajorsToSelection(string selectionId, [FromBody] List<string> majorIds)
        {
            try
            {
                var result = await _adminPublicSelectionService.AddMajorsToSelectionAsync(selectionId, majorIds);
                return result
                    ? ResultHelper.Success("专业添加成功")
                    : ResultHelper.Error("专业添加失败");
            }
            catch (Exception ex)
            {
                return ResultHelper.Error($"添加专业失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 从选课时间段移除专业
        /// </summary>
        [HttpPost("{selectionId}/majors/remove")]
        public async Task<ApiResult> RemoveMajorsFromSelection(string selectionId, [FromBody] List<string> majorIds)
        {
            try
            {
                var result = await _adminPublicSelectionService.RemoveMajorsFromSelectionAsync(selectionId, majorIds);
                return result
                    ? ResultHelper.Success("专业移除成功")
                    : ResultHelper.Error("专业移除失败");
            }
            catch (Exception ex)
            {
                return ResultHelper.Error($"移除专业失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 验证选课时间段时间是否有效
        /// </summary>
        [HttpPost("validate-time")]
        public async Task<ApiResult> ValidateSelectionTime([FromBody] ValidateSelectionTimeDto dto)
        {
            try
            {
                // 只验证开始时间早于结束时间
                var isValid = dto.BeginTime < dto.EndTime;

                return ResultHelper.Success(new { IsValid = isValid });
            }
            catch (Exception ex)
            {
                return ResultHelper.Error($"验证选课时间失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 处理选课结果
        /// </summary>
        [HttpPost("process")]
        public async Task<ApiResult> ProcessSelectionResult([FromBody] ProcessSelectionResultDto dto)
        {
            try
            {
                var result = await _adminPublicSelectionService.ProcessSelectionResultAsync(dto.SelectionId, dto.ForceProcess);
                return result
                    ? ResultHelper.Success("选课结果处理成功")
                    : ResultHelper.Error("选课结果处理失败");
            }
            catch (Exception ex)
            {
                return ResultHelper.Error($"处理选课结果失败: {ex.Message}");
            }
        }

        // 添加获取所有课程的接口
        [HttpGet("courses/all")]
        public async Task<ApiResult> GetAllCourses()
        {
            try
            {
                var courses = await _adminPublicSelectionService.GetAllCoursesAsync();
                return ResultHelper.Success(courses);
            }
            catch (Exception ex)
            {
                return ResultHelper.Error($"获取课程失败: {ex.Message}");
            }
        }

        // 添加获取所有专业的接口
        [HttpGet("majors/all")]
        public async Task<ApiResult> GetAllMajors()
        {
            try
            {
                var majors = await _adminPublicSelectionService.GetAllMajorsAsync();
                return ResultHelper.Success(majors);
            }
            catch (Exception ex)
            {
                return ResultHelper.Error($"获取专业失败: {ex.Message}");
            }
        }

        // 添加获取所有课程ID的接口
        [HttpGet("courses/all-ids")]
        public async Task<ApiResult> GetAllCourseIds()
        {
            try
            {
                var courseIds = await _adminPublicSelectionService.GetAllCourseIdsAsync();
                return ResultHelper.Success(courseIds);
            }
            catch (Exception ex)
            {
                return ResultHelper.Error($"获取课程ID失败: {ex.Message}");
            }
        }

        // 添加获取所有专业ID的接口
        [HttpGet("majors/all-ids")]
        public async Task<ApiResult> GetAllMajorIds()
        {
            try
            {
                var majorIds = await _adminPublicSelectionService.GetAllMajorIdsAsync();
                return ResultHelper.Success(majorIds);
            }
            catch (Exception ex)
            {
                return ResultHelper.Error($"获取专业ID失败: {ex.Message}");
            }
        }
    }

    // 辅助DTO类
    public class ValidateSelectionTimeDto
    {
        public DateTime BeginTime { get; set; }
        public DateTime EndTime { get; set; }
        public string? ExcludeSelectionId { get; set; }
    }
}