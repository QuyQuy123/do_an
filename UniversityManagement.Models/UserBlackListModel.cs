namespace UniversityManagement.Models
{
    public class UserBlackListModel
    {
        public string Id { get; set; }
        public string PhoneNumber { get; set; }
        public string ProductId { get; set; }
        public string PurchaseMethod { get; set; }
        public string EffectiveDate { get; set; }
        public string ExpiredDate { get; set; }
        public string Reason { get; set; }
    }
    public class UserBlackListSearchModel
    {
        public string PhoneNumber { get; set; }
        public string ProductId { get; set; }
        public string CreatedFrom { get; set; }
        public string CreatedTo { get; set; }
        public bool? Status { get; set; }
        public int PageSize { get; set; }
        public int PageNumber { get; set; }
    }
    public class UserBlackListResultModel
    {
        public string Id { get; set; }
        public string PhoneNumber { get; set; }
        public string ProductName { get; set; }
        public string PurchaseMethod { get; set; }
        public string EffectiveDate { get; set; }
        public string ExpiredDate { get; set; }
        public string CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public string LastUpdatedDate { get; set; }
        public string LastUpdatedBy { get; set; }
        public string ProductId { get; set; }
        public string Reason { get; set; }
        public bool Status { get; set; }
    }

}
