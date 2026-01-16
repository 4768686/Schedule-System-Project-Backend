using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Dto.Invigilate
{
    // 座位安排数据传输对象
    public class SeatArrangementDto
    {
        // 一个二维列表，代表了整个教室的座位安排
        // 每个元素是一个 StudentSeatInfo 对象，表示该座位上的学生信息，也可能是空位(null)
        public List<List<StudentSeatInfo?>> SeatingPlan { get; set; } = new List<List<StudentSeatInfo?>>();
    }
}
