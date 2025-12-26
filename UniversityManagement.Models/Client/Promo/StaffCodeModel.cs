using static UniversityManagement.Common.Helpers.AttributeHelper;

namespace UniversityManagement.Models.Client.Promo
{
    [ValidateSQLInjectionValue]
    public class StaffCodeModel
    {
        public string Code { get; set; }
        public int? OrderId { get; set; }
    }
}
