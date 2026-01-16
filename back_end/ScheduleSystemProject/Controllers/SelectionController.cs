using Interface;
using Microsoft.AspNetCore.Mvc;
using Model.Dto.Selection;
using Model.Other;
using System;
using System.Threading.Tasks;
using WebAPI.Config;

namespace WebAPI.Controllers
{
    [Route("api/selection")]
    [ApiController]
    public class SelectionController : BaseController
    {
        private readonly ISelectCourseService _selectCourseService;

        public SelectionController(ISelectCourseService selectCourseService)
        {
            _selectCourseService = selectCourseService;
        }

        [HttpGet("available-rounds/{studentId}")]
        public async Task<ApiResult> AvailableRounds(string studentId)
        {
            try
            {
                var rounds = await _selectCourseService.GetAvailableSelectionRounds(studentId);
                return ResultHelper.Success(rounds);
            }
            catch (Exception ex)
            {
                return ResultHelper.Error($"获取选课轮次失败: {ex.Message}");
            }
        }
    }
}