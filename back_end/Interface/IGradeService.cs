using Model.Dto.Grade;
using Model.Other;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Interface
{
    public interface IGradeService
    {
        /// <summary>
        /// 获取教师成绩登记课程列表
        /// </summary>
        /// <param name="teacherId"></param>
        /// <returns></returns>
        Task<List<GradeCourseRes>> GetGradeCourses(string teacherId);

        /// <summary>
        /// 生成成绩登记Excel文件
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        Task<byte[]> GenerateGradeExcel(GenerateGradeExcelReq req);

        /// <summary>
        /// 上传并解析成绩Excel文件
        /// </summary>
        /// <param name="req"></param>
        /// <param name="excelData"></param>
        /// <returns></returns>
        Task<ApiResult> UploadGradeExcel(UploadGradeExcelReq req, byte[] excelData);
    }
}
