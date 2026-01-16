using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Dto.Qrcode
{
    public class SignRes
    {
        public string StudentId { get; set; } = null!;
        public string StudentName { get; set; } = null!;
        public string SignTime { get; set; } = null!;


    }
}
