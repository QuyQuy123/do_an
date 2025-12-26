using System;

namespace UniversityManagement.Models.Common
{
    public class PagingModel
    {
        public PagingModel()
        {
            PageIndex = 1;
            PageSize = 10;
            PageCount = 0;
        }
        public int PageSize { get; set; }
        public int PageIndex { get; set; }
        public int PageCount { get; set; }
        public int FirstRowOnPage
        {
            get
            {
                return (PageIndex - 1) * PageSize + 1;
            }
        }
        public int LastRowOnPage
        {
            get
            {
                return Math.Min(PageIndex * PageSize, PageCount);
            }
        }
    }
}
