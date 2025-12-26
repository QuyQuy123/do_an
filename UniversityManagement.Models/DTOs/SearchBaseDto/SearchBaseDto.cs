using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static UniversityManagement.Common.Constants;

namespace UniversityManagement.Models.DTOs.PagingDto
{
    public class SearchBaseDto
    {
        private string? _searchTerm;
        public string? SearchTerm { get { return string.IsNullOrEmpty(_searchTerm) ? _searchTerm : _searchTerm.Trim(); } set { _searchTerm = value; } }
        public string? Name { get; set; }
        public string? Code { get; set; }
        public string? Sorting { get; set; }
        public int PageSize { get; set; } = 1;
		public int PageIndex { get; set; } = PageList.Default;

		private DateTime? _maxCreatedDate;

        public DateTime? MaxCreatedDate { get { return ConvertToTimeZone(_maxCreatedDate); } set { _maxCreatedDate = value; } }
        private DateTime? _minCreatedDate;
        public DateTime? MinCreatedDate { get { return ConvertToTimeZone(_minCreatedDate); } set { _minCreatedDate = value; } }
        private DateTime? _maxLastUpdatedDate;
        public DateTime? MaxLastUpdatedDate { get { return ConvertToTimeZone(_maxLastUpdatedDate); } set { _maxLastUpdatedDate = value; } }
        private DateTime? _minLastUpdatedDate;
        public DateTime? MinLastUpdatedDate { get { return ConvertToTimeZone(_minLastUpdatedDate); } set { _minLastUpdatedDate = value; } }

        public DateTime? ConvertToTimeZone(DateTime? value)
        {
            if (value.HasValue)
                return TimeZoneInfo.ConvertTimeFromUtc(value.Value, TimeZoneInfo.Local);
            return null;
        }
    }
}
