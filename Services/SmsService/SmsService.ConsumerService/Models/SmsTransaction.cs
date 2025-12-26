using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmsService.ConsumerService.Models
{
    public class SmsTransaction
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public int SmsId { get; set; }
        [ForeignKey("SmsId")]
        public Sms Sms { get; set; }
        public DateTime SendTime { get; set; }
        public string MessageCode { get; set; }
        public string Content { get; set; }
        public string Msisdn { get; set; }
        public string BrandName { get; set; }
        public string IsUnsigned { get; set; }
    }
}
