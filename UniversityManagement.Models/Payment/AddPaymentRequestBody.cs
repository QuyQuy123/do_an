using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityManagement.Common;

namespace UniversityManagement.Models.Payment
{
    public class AddPaymentRequestBody
    {
        public decimal TotalFee { get; set; }
        public int GradeId { get; set; }
        public PaymentType PaymentType { get; set; }
       
    }
}
