using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Model.Dto.InstructorSelection
{
    public class InstructorSelectionRoundDto
    {
        public string SelectionId { get; set; } = null!;
        public string Information { get; set; } = null!;
        public DateTime BeginTime { get; set; }
        public DateTime EndTime { get; set; }
        public bool IsActive { get; set; }
    }
}
