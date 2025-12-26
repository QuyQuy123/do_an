using System;
using System.Collections.Generic;

namespace UniversityManagement.Models
{
    public class ExcelExportModel<T> where T : class
    {
        public string ProviderName { get; set; }
        public string ProductName { get; set; }
        public string ProviderCode { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public List<T> Items { get; set; }
        public string TotalAmountText { get; set; }
        public string Day { get { return DateTime.Now.Day.ToString(); } }
        public string Month { get { return DateTime.Now.Month.ToString(); } }
        public string Year { get { return DateTime.Now.Year.ToString(); } }
    }

    public class ExcelExportCompare
    {
        public string PolicyCode { get; set; }
        public string DateExp { get; set; }
        public string ProviderName { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string TotalAmountText { get; set; }
        public string Day { get { return DateTime.Now.Day.ToString(); } }
        public string Month { get { return DateTime.Now.Month.ToString(); } }
        public string Year { get { return DateTime.Now.Year.ToString(); } }
    }

    public class ReportDataModel<T> where T : class
    {
        public List<T> Items { get; set; }
        public int TotalPolicy { get; set; }
        public int AvgPolicy { get; set; }
        public int TotalCustomer { get; set; }
        public int AvgCustomer { get; set; }
        public decimal TotalCommission { get; set; }
        public decimal AvgCommission { get; set; }
    }
}
