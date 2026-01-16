using Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Model.Dto.MyInvigilate;
using Model.Other;
using System;
using System.Threading.Tasks;
using WebAPI.Config;
using WebAPI.Controllers;

namespace ScheduleSystemProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class MyInvigilateController : BaseController
    {
        private readonly IMyInvigilateService _myInvigilateService;
        private readonly ILogger<MyInvigilateController> _logger;

        public MyInvigilateController(IMyInvigilateService myInvigilateService, ILogger<MyInvigilateController> logger)
        {
            _myInvigilateService = myInvigilateService;
            _logger = logger;
        }

        /// <summary>
        /// 获取教师监考课程列表
        /// </summary>
        /// <param name="teacherId"></param>
        /// <returns></returns>
        [HttpGet("courses/{teacherId}")]
        public async Task<ApiResult> GetInvigilateCourses(string teacherId)
        {
            try
            {
                if (string.IsNullOrEmpty(teacherId))
                {
                    return ResultHelper.Error("教师ID不能为空");
                }

                var courses = await _myInvigilateService.GetInvigilateCourses(teacherId);
                _logger.LogInformation("[MyInvigilateController] GetInvigilateCourses done, teacherId={TeacherId}, resultCount={Count}", teacherId, courses?.Count ?? 0);
                return ResultHelper.Success(courses);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[MyInvigilateController] 获取监考课程列表失败: {Message}", ex.Message);
                return ResultHelper.Error("获取监考课程列表失败");
            }
        }

        /// <summary>
        /// 生成座位表
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        [HttpPost("generate-seating")]
        public async Task<ApiResult> GenerateSeatingChart([FromBody] GenerateSeatingReq req)
        {
            try
            {
                _logger.LogInformation("MyInvigilate generate-seating start");
                if (!ModelState.IsValid)
                {
                    return ResultHelper.Error("参数验证失败");
                }
                _logger.LogInformation("MyInvigilate generate-seating middle");

                var result = await _myInvigilateService.GenerateSeatingChart(req);
                _logger.LogInformation("MyInvigilate generate-seating end");
                return result;
               
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "生成座位表失败");
                return ResultHelper.Error("生成座位表失败");
            }
        }
    }
}
