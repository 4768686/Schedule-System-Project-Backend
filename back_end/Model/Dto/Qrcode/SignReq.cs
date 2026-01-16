using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Dto.Qrcode
{
    public class SignReq
    {
        public string CourseId { get; set; } = null!;
        public string ClassId {  get; set; } = null!;
        public string SignId { get; set; } = null!;

    }
}
