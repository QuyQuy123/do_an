using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityManagement.Common;

namespace UniversityManagement.Models.QueryModel
{
    public class SearchModel
    {
        /// <summary>
        /// Chuỗi tìm kiếm
        /// </summary>
        public string SearchString { get; set; } = "";
        /// <summary>
        /// Trang tìm kiếm
        /// </summary>
        public int PageIndex { get; set; } = 1;
        /// <summary>
        /// Số bản ghi trên 1 trang
        /// </summary>
        public int PageSize { get; set; } = 10;
        public int PlatformId { get; set; } = 10;
    }


   
}
