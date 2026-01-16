using Model.Dto.MyInvigilate;
using Model.Other;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Interface
{
    public interface IMyInvigilateService
    {
        /// <summary>
        /// 获取教师监考课程列表
        /// </summary>
        /// <param name="teacherId"></param>
        /// <returns></returns>
        Task<List<InvigilateCourseRes>> GetInvigilateCourses(string teacherId);

        /// <summary>
        /// 生成座位表
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        Task<ApiResult> GenerateSeatingChart(GenerateSeatingReq req);
    }
}
