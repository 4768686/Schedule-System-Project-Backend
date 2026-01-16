using Model.Dto.ExamApply;
using Model.Entitys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface
{
    public interface IExamApplyService
    {
        Task<List<ExamApplyRes>> GetApplyListByTeacher(string teacherId); // 获取指定教师的所有考试申请列表
        Task<bool> CreateApply(ExamApplyCreateReq req, string teacherId);// 创建一个新的考试申请
        Task<List<Building>> GetBuildings();// 获取所有教学楼列表
        Task<List<Classroom>> GetAvailableClassrooms(DateTime startTime, int duration, string buildingId);// 获取指定时间段内可用的教室列表
        Task<List<TeacherCourseRes>> GetCoursesByTeacher(string teacherId);// 获取指定教师所教的课程和班级列表
        Task<(byte[] fileContents, string fileName)> DownloadPaper(string applyId);// 下载指定考试申请的试卷文件
        Task<bool> CancelApply(string applyId);// 取消指定的考试申请
    }
}
