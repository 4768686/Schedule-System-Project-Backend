using Microsoft.AspNetCore.Mvc;
using Interface;
using Model.Dto.MyTeaching;
using Model.Other;

namespace ScheduleSystemProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MyTeachingController : ControllerBase
    {
        private readonly IMyTeachingService _myTeachingService;

        public MyTeachingController(IMyTeachingService myTeachingService)
        {
            _myTeachingService = myTeachingService;
        }

        /// <summary>
        /// 获取我的授课信息
        /// </summary>
        [HttpGet("courses")]
        public async Task<ApiResult> GetMyTeaching([FromQuery] MyTeachingSearchParams searchParams)
        {
            try
            {
                Console.WriteLine("=== MyTeachingController.GetMyTeaching 开始 ===");
                Console.WriteLine($"查询参数: {System.Text.Json.JsonSerializer.Serialize(searchParams)}");

                var result = await _myTeachingService.GetMyTeachingAsync(searchParams);
                
                Console.WriteLine("=== MyTeachingController.GetMyTeaching 完成 ===");
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"获取我的授课信息控制器异常: {ex.Message}");
                return ResultHelper.Error($"获取授课信息失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 获取我的授课课程班级列表
        /// </summary>
        [HttpGet("classes")]
        public async Task<ApiResult> GetMyTeachingClasses([FromQuery] MyTeachingSearchParams searchParams)
        {
            try
            {
                var result = await _myTeachingService.GetMyTeachingClassesAsync(searchParams);
                return result;
            }
            catch (Exception ex)
            {
                return ResultHelper.Error($"获取课程班级列表失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 获取指定班级的学生信息
        /// </summary>
        [HttpGet("students")]
        public async Task<ApiResult> GetClassStudents([FromQuery] MyTeachingSearchParams searchParams)
        {
            try
            {
                var result = await _myTeachingService.GetClassStudentsAsync(searchParams);
                return result;
            }
            catch (Exception ex)
            {
                return ResultHelper.Error($"获取班级学生信息失败: {ex.Message}");
            }
        }
    }
}
