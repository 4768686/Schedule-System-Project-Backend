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
    [Route("api/InstructorSelection")]
    [ApiController]
    public class SelectInstructorController : ControllerBase
    {
        private readonly ISelectInstructorService _selectInstructorService;

        public SelectInstructorController(ISelectInstructorService selectInstructorService)
        {
            _selectInstructorService = selectInstructorService;
        }


        [HttpGet("available-rounds")]
        public async Task<ApiResult> AvailableRounds()
        {
            try
            {
                string studentId = "";
                var rounds = await _selectInstructorService.GetAvailableInstructorSelections(studentId);
                return ResultHelper.Success(rounds);
            }
            catch (Exception ex)
            {
                return ResultHelper.Error($"获取选导师轮次失败: {ex.Message}");
            }
        }

        [HttpGet("all-instructors/{studentId}")]
        public async Task<ApiResult> GetAllInstructors(string studentId)
        {
            try
            {
                var instructors = await _selectInstructorService.GetAllInstructors(studentId);
                return ResultHelper.Success(instructors);
            }
            catch (Exception ex)
            {
                return ResultHelper.Error($"获取导师列表失败: {ex.Message}");
            }
        }

        [HttpPost("select/{studentId}/{teacherId}")]
        public async Task<ApiResult> SelectInstructor(string studentId, string teacherId)
        {
            try
            {
                bool result = await _selectInstructorService.SelectInstructor(studentId, teacherId);
                return result ? ResultHelper.Success("导师选择成功") : ResultHelper.Error("选择导师失败");
            }
            catch (Exception ex)
            {
                return ResultHelper.Error($"选择导师失败: {ex.Message}");
            }
        }

        [HttpPost("save/{studentId}")]
        public async Task<ApiResult> SaveInstructorSelection(string studentId)
        {
            try
            {
                bool result = await _selectInstructorService.SaveInstructorSelection(studentId);
                return result ? ResultHelper.Success("保存成功") : ResultHelper.Error("保存失败");
            }
            catch (Exception ex)
            {
                return ResultHelper.Error($"保存失败: {ex.Message}");
            }
        }

        [HttpPost("withdraw/{studentId}")]
        public async Task<ApiResult> WithdrawInstructor(string studentId)
        {
            try
            {
                bool result = await _selectInstructorService.WithdrawInstructor(studentId);
                return result ? ResultHelper.Success("退选成功") : ResultHelper.Error("退选失败");
            }
            catch (Exception ex)
            {
                return ResultHelper.Error($"退选失败: {ex.Message}");
            }
        }

        [HttpGet("information/{selectionId}/{studentId}")]
        public async Task<ApiResult> GetSelectionInformation(string studentId, string selectionId)
        {
            try
            {
                var selectionInfo = await _selectInstructorService.GetInstructorSelectionById(selectionId);

                if (selectionInfo == null)
                {
                    return ResultHelper.Error("未找到该选课轮次信息");
                }

                return ResultHelper.Success(selectionInfo);
            }
            catch (Exception ex)
            {
                return ResultHelper.Error($"查询失败: {ex.Message}");
            }
        }
    }
}