using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using UniversityManagement.Common;
using UniversityManagement.Common.Helpers;
using UniversityManagement.Data.Models;
using X.PagedList;

namespace UniversityManagement.Models
{
    public class RequestPaymentViewModel
	{
        public RequestPaymentViewModel()
        {
            PageList = new List<SelectListItem>()
            {
                new SelectListItem { Value= Constants.PageList.Size10, Text= Constants.PageList.Size10 },
                new SelectListItem { Value= Constants.PageList.Size20, Text= Constants.PageList.Size20 },
                new SelectListItem { Value= Constants.PageList.Size50, Text= Constants.PageList.Size50}
            };
            
        }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int TotalItem { get; set; }
        public string SearchString { get; set; }
        public Guid? ProductId { get; set; }
        public List<SelectListItem> StatusList { get; set; }
        public string StartDate { get; set; }
        public string FromDateString { get; set; }
        public string ToDateString { get; set; }
        public string EndDate { get; set; }
        public List<SelectListItem> PageList { get; set; }
        public List<SelectListItem> PaymentStatusList { get; set; }
    }
}
