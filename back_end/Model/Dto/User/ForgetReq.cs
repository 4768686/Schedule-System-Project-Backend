using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Dto.User
{
    public class Forgetreq
    {
        public string Id { get; set; } = null!;
        public string VerificationCode { get; set; } = null!;
        public string NewPassWord { get; set; } = null!;
        

    }
}
