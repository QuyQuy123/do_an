using System;
using MongoDB.Bson;

namespace UniversityManagement.Models
{
    public class AdviceCustomerModel
    {
        public ObjectId Id { get; set; }
        public string PhoneNumber { get; set; }
        public string Status { get; set; }
        public string ProductName { get; set; }
        public string ProductCode { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
