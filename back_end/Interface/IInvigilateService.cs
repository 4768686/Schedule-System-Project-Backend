using Model.Dto.Invigilate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface
{
    public interface IInvigilateService
    {
        Task<List<InvigilateDto>> GetInvigilateList(string teacherId);// 获取监考信息列表
        Task<SeatArrangementDto> GenerateSeatArrangement(SeatArrangementRequest req);// 生成座位安排
    }
}