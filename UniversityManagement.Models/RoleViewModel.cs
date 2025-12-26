using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using UniversityManagement.Common;
using X.PagedList;

namespace UniversityManagement.Models
{
    public class RoleViewModel
    {
        public RoleViewModel()
        {
            PageList = new List<SelectListItem>()
            {
                new SelectListItem() { Value= Constants.PageList.Size10, Text= Constants.PageList.Size10 },
                new SelectListItem() { Value= Constants.PageList.Size20, Text= Constants.PageList.Size20 },
                new SelectListItem() { Value= Constants.PageList.Size50, Text= Constants.PageList.Size50}
            };
        }

        public StaticPagedList<RoleModel> RoleModel { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public string SearchString { get; set; }
        public List<SelectListItem> PageList { get; set; }
    }
}
