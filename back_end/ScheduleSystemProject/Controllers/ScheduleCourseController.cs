// ScheduleCourseController.cs
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using Model.Dto.ScheduleCourse;
using ScheduleCourseService.Interfaces;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ScheduleCourseController : ControllerBase
    {
        private readonly IScheduleCourseService _scheduleCourseService;

        public ScheduleCourseController(IScheduleCourseService scheduleCourseService)
        {
            _scheduleCourseService = scheduleCourseService;
        }

        [HttpGet("GetAllCourses")]
        public async Task<ActionResult<IEnumerable<ScheduleCourseDto>>> GetAllCourses()
        {
            var courses = await _scheduleCourseService.GetAllCoursesAsync();
            return Ok(courses);
        }

        [HttpPost("Schedule")]
        public async Task<ActionResult<IEnumerable<ScheduleCourseDto>>> Schedule([FromBody] ScheduleRequest request)
        {
            var result = await _scheduleCourseService.ScheduleCoursesAsync(
                request.Year,
                request.Semester,
                request.Constraints
            );
            return Ok(result);
        }
    }

    public class ScheduleRequest
    {
        public string Year { get; set; }
        public string Semester { get; set; }
        public List<string> Constraints { get; set; }
    }
}