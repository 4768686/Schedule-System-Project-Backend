using Model.Dto.WeeklyCourse;
using Model.Other;

namespace Interface
{
    public interface IWeeklyCourseService
    {
        /// <summary>
        /// 获取学生课表
        /// </summary>
        Task<ApiResult> GetStudentScheduleAsync(WeeklyScheduleSearchParams searchParams);
        
        /// <summary>
        /// 获取教师课表
        /// </summary>
        Task<ApiResult> GetTeacherScheduleAsync(WeeklyScheduleSearchParams searchParams);
        
        /// <summary>
        /// 获取周课表（通用）
        /// </summary>
        Task<ApiResult> GetWeeklyScheduleAsync(WeeklyScheduleSearchParams searchParams);
        
        /// <summary>
        /// 获取管理员周课表（显示所有课程）
        /// </summary>
        Task<ApiResult> GetAdminWeeklyScheduleAsync(WeeklyScheduleSearchParams searchParams);

    }
}
