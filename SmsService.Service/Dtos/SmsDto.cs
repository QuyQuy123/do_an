using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmsService.Service.Dtos
{
    public class SmsDto
    {
        public string PhoneNumber { get; set; }
        public string BrandName { get; set; }
        public string MessageCode { get; set; }
        public string[] Params { get; set; }
        public bool IsUnsigned { get; set; }
        public string Token { get; set; }
    }
}
