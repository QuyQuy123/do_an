using System.ComponentModel.DataAnnotations;
using UniversityManagement.Models.Resources;

public interface IFAQsClientModel
{
    int Id { get; set; }
    string Title { get; set; }
    string Content { get; set; }
}
public class FAQsClientModel : IFAQsClientModel
{
    public int Id { get; set; }

    [Required(ErrorMessageResourceName = "FieldEmpty", ErrorMessageResourceType = typeof(ValidationMessages))]
    [MaxLength(25000, ErrorMessageResourceName = "MaxLengt25000", ErrorMessageResourceType = typeof(Messages))]
    [Display(Name = "FAQTitle", ResourceType = typeof(Messages))]
    public string Title { get; set; }

    [Required(ErrorMessageResourceName = "FieldEmpty", ErrorMessageResourceType = typeof(ValidationMessages))]
    [MaxLength(25000, ErrorMessageResourceName = "MaxLengt25000", ErrorMessageResourceType = typeof(Messages))]
    [Display(Name = "FAQContent", ResourceType = typeof(Messages))]
    public string Content { get; set; }
}
