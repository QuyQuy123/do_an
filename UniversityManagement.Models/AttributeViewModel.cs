using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using X.PagedList;

namespace UniversityManagement.Models
{
    public class AttributeViewModel
    {
        public AttributeViewModel()
        {
            PageList = new List<SelectListItem>()
            {
             new SelectListItem() { Value="10", Text= "10" },
             new SelectListItem() { Value="20", Text= "20" },
             new SelectListItem() { Value="50", Text= "50" },
            };
            StatusList = new List<SelectListItem>()
            {
                new SelectListItem() { Value= string.Empty, Text= "Tất cả" },
                new SelectListItem() { Value= "true", Text= "Active" },
                new SelectListItem() { Value= "false", Text= "Deactive" }
            };
        }

        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public string SearchString { get; set; }
        public string IsActive { get; set; }
        public List<SelectListItem> PageList { get; set; }
        public List<SelectListItem> StatusList { get; set; }
    }
}
