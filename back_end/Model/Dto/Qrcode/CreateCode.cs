using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Dto.Qrcode
{
    public class CreateCode
    {
        public string TeacherId { get; set; } = null!;
        public string CourseId { get; set; } = null!;
        public string ClassId { get; set; } = null!;

    }
}
