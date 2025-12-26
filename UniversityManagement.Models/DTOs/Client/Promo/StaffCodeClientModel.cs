using static UniversityManagement.Common.Helpers.AttributeHelper;

[ValidateSQLInjectionValue]
    public class StaffCodeClientModel
    {
        public string Code { get; set; }
        public int? OrderId { get; set; }
    }
