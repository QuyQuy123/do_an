using System.Collections.Generic;
using UniversityManagement.Common.Helpers;   
namespace UniversityManagement.Models.DTOs.PagingDto
{
	public class PagingResultDto<T> 
    {
        public List<T> Items { get; set; }
        public List<Dictionary<string, string>> TableColumns { get; set; }
        public long TotalCount { get; set; }

        public PagingResultDto(long totalCount, List<T> items)
        {
            TotalCount = totalCount;
            Items = items;
        }
    }
}
