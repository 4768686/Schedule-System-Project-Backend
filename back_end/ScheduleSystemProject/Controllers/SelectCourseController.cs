// SelectCourseController.cs
using Microsoft.AspNetCore.Mvc;
using Model.Dto.SelectCourse;
using Model.Entitys;
using Model.Other;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Config;
using Interface;
using Service;

namespace WebAPI.Controllers
{
    [Route("api/selectcourse")]
    [ApiController]
    public class SelectCourseController : ControllerBase
    {
        private readonly ISqlSugarClient _db;
        private readonly ISelectCourseService _selectCourseService;

        public SelectCourseController(
            ISqlSugarClient db,
            ISelectCourseService selectCourseService)
        {
            _db = db;
            _selectCourseService = selectCourseService;
        }

        /// <summary>
        /// 获取学生已选课程列表
        /// </summary>
        [HttpGet("getcourse/{StudentId}/{selectionId}")]
        public async Task<ApiResult> StudentCourses(string studentId, string selectionId = null)
        {
            try
            {
                var courses = await _selectCourseService.GetStudentCourses(studentId, selectionId);
                return ResultHelper.Success(courses);
            }
            catch (Exception ex)
            {
                return ResultHelper.Error($"获取已选课程失败: {ex.Message}");
            }
        }

        [HttpGet("get-available-course/{studentId}/{selectionId}")]
        public async Task<ApiResult> AvailableCourses(string studentId, string selectionId)
        {
            try
            {
                var courses = await _selectCourseService.GetAvailableCourses(studentId, selectionId);
                return ResultHelper.Success(courses);
            }
            catch (Exception ex)
            {
                return ResultHelper.Error($"获取可选课程失败: {ex.Message}");
            }
        }

        [HttpGet("get/{studentId}/{courseId}")]
        public async Task<ApiResult> Classes(string courseId, string studentId)
        {
            try
            {
                var classes = await _selectCourseService.GetClassesByCourse(courseId, studentId);
                return ResultHelper.Success(classes);
            }
            catch (Exception ex)
            {
                return ResultHelper.Error($"获取班级信息失败: {ex.Message}");
            }
        }

        [HttpPost("add-course/{studentId}/{courseId}/{selectionId}")]
        public async Task<ApiResult> AddCourse(string studentId, string courseId, string selectionId)
        {
            try
            {
                bool result = await _selectCourseService.AddCourse(studentId, courseId, selectionId);
                return result
                    ? ResultHelper.Success("课程已添加到列表")
                    : ResultHelper.Error("添加课程失败");
            }
            catch (Exception ex)
            {
                return ResultHelper.Error($"添加课程失败: {ex.Message}");
            }
        }

        [HttpPost("select-class/{studentId}/{courseId}/{classId}")]
        public async Task<ApiResult> SelectClass(string studentId, string courseId, string classId)
        {
            try
            {
                bool result = await _selectCourseService.SelectClass(studentId, courseId, classId);
                return result
                    ? ResultHelper.Success("班级选择成功")
                    : ResultHelper.Error("选择班级失败");
            }
            catch (Exception ex)
            {
                return ResultHelper.Error($"选择班级失败: {ex.Message}");
            }
        }

        [HttpDelete("del/{studentId}/{courseId}")]
        public async Task<ApiResult> Remove(string studentId, string courseId)
        {
            try
            {
                bool result = await _selectCourseService.RemoveCourse(studentId, courseId);
                return result
                    ? ResultHelper.Success("课程已移除")
                    : ResultHelper.Error("移除课程失败");
            }
            catch (Exception ex)
            {
                return ResultHelper.Error($"移除课程失败: {ex.Message}");
            }
        }

        [HttpPost("save/{studentId}")]
        public async Task<ApiResult> Save(string studentId)
        {
            try
            {
                bool result = await _selectCourseService.SaveCourses(studentId);
                return result
                    ? ResultHelper.Success("课表保存成功")
                    : ResultHelper.Error("没有可保存的预选课程");
            }
            catch (Exception ex)
            {
                return ResultHelper.Error($"保存课表失败: {ex.Message}");
            }
        }
    }
}