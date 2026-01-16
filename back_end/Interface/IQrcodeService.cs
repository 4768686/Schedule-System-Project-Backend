using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model.Dto.Qrcode;
using Model.Entitys;
namespace Interface
{
    public interface IQrcodeService
    {
        //根据老师的ID获取对应的班级
        Task<List<ClassList>> GetClassList(string TeacherId);

        //获取已经签到的学生的列表
        Task<List<SignRes>> GetCheckedInStudents(SignReq req);

        //添加新签到的学生
        Task<bool> AddCheckedInStudent(Sign sign);
    }
}