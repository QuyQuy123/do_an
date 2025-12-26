using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using X.PagedList;

namespace UniversityManagement.Models
{
    public class CustomerViewModel
    {
        public CustomerViewModel()
        {
            PageList = new List<SelectListItem>()
            {
                 new SelectListItem() { Value="10", Text= "10" },
                 new SelectListItem() { Value="20", Text= "20" },
                 new SelectListItem() { Value="50", Text= "50" }
            };
        }

        public StaticPagedList<CustomerModel> CustomerModels { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int Total { get; set; }
        public string SearchString { get; set; }
        public List<SelectListItem> PageList { get; set; }
        public string PhoneNumber { get; set; }
    }
}
