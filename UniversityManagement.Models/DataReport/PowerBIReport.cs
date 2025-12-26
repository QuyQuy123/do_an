using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace UniversityManagement.Models.DataReport
{
    public class PowerBIProduct
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string ProviderName { get; set; }
        public string ProviderCode { get; set; }
    }
    public class PowerBIProductPack
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public Guid ProductId { get; set; }
        [ForeignKey("ProductId")]
        public PowerBIProduct Product { get; set; }
    }

    public class PowerBIProductPackDetail
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public Guid ProductPackId { get; set; }
        public PowerBIProductPack ProductPack { get; set; }
    }
    public class PowerBIPolicyTransaction
    {
        public string ProductName { get; set; }
        public string ProductCode { get; set; }
        public string CategoryName { get; set; }
        public string ProductPackName { get; set; }
        public string ProductPackCode { get; set; }
        public string Cycle { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal TotalAmountVDS { get; set; }
        public int TotalTransaction { get; set; }
        public Guid ProductPackDetailId { get; set; }
        public Guid ProductPackId { get; set; }
        public Guid ProductId { get; set; }
        public string TransactionDate { get; set; }
        public string IsPromo { get; set; }
        public string PolicyGroup { get; set; }
        public string ProcessName { get; set; }
        public string Gender { get; set; }
        public string AgeRange { get; set; }
        public string PurchaseMethod { get; set; }
    }
    public class PowerBICustomerReport
    {
        public string CustomerSource { get; set; }
        public DateTime CreatedDate { get; set; }
        public int Total { get; set; }
        public int TotalLogin { get; set; }
    }
    public class PowerBIIndemnityRequest
    {
        public string ProductCode { get; set; }
        public string Status { get; set; }
        public int Total { get; set; }
        public decimal Amount { get; set; }
        public DateTime CreateDate { get; set; }
    }
    public class PowerBIReport
    {
        public List<PowerBIIndemnityRequest> IndemnityRequests { get; set; }
        public List<PowerBICustomerReport> CustomerReports { get; set; }
        public List<PowerBIPolicyTransaction> PolicyTransactions { get; set; }
    }
}
