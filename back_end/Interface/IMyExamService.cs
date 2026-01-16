using Model.Dto.MyExam;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Interface
{
    public interface IMyExamService
    {
        /// <summary>
        /// 获取学生考试列表
        /// </summary>
        /// <param name="studentId"></param>
        /// <returns></returns>
        Task<List<MyExamRes>> GetMyExams(string studentId);
    }
}
