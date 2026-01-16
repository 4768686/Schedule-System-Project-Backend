using Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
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
    public class MyExamController : BaseController
    {
        private readonly IMyExamService _myExamService;
        private readonly ILogger<MyExamController> _logger;

        public MyExamController(IMyExamService myExamService, ILogger<MyExamController> logger)
        {
            _myExamService = myExamService;
            _logger = logger;
        }

        /// <summary>
        /// 获取学生考试列表
        /// </summary>
        /// <param name="studentId"></param>
        /// <returns></returns>
        [HttpGet("exams/{studentId}")]
        public async Task<ApiResult> GetMyExams(string studentId)
        {
            try
            {
                if (string.IsNullOrEmpty(studentId))
                {
                    return ResultHelper.Error("学生ID不能为空");
                }

                _logger.LogInformation("[MyExamController] GetMyExams start, studentId={StudentId}", studentId);

                var exams = await _myExamService.GetMyExams(studentId);
                
                _logger.LogInformation("[MyExamController] GetMyExams done, studentId={StudentId}, resultCount={Count}", 
                    studentId, exams?.Count ?? 0);
                
                return ResultHelper.Success(exams);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[MyExamController] 获取学生考试列表失败: {Message}", ex.Message);
                return ResultHelper.Error("获取学生考试列表失败");
            }
        }
    }
}
