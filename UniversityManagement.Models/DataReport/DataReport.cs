using System;
using System.Collections.Generic;

namespace UniversityManagement.Models.DataReport
{
    public class DataReport
    {
        public string ProductCode { get; set; }
        public string PurchaseMethod { get; set; }
        public string GroupType { get; set; }
        public string PaymentMethod { get; set; }
        public string CycleType { get; set; }
        public string ProcessName { get; set; }
        public int TotalSubscription { get; set; }
        public int TotalTransaction { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime TransactionDate { get; set; }
    }
    public class DataReportResponse
    {
        public List<DataReportDetail> DataReportDetails { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string FromDateOld { get; set; }
        public string ToDateOld { get; set; }
        public int TotalPolicyNew { get; set; }
        public int TotalPolicyAvg { get; set; }
        public int TotalCustomerNew { get; set; }
        public int TotalCustomerAvg { get; set; }
        public decimal TotalAmountNew { get; set; }
        public decimal TotalAmountAvg { get; set; }
    }
    public class DataReportDetail
    {
        public string ProductCode { get; set; }
        public DateTime TransactionDate { get; set; }
        public string GroupType { get; set; }
        public int TotalPolicyNew { get; set; }
        public int TotalPolicyExtend { get; set; }
        public decimal TotalAmountNew { get; set; }
        public decimal TotalAmountExtend { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal TotalComissionAmountPayGate { get; set; }
        public decimal TotalComissionAmountViettin { get; set; }
        public decimal TotalComissionAmountViettinAvg { get; set; }
    }
}
