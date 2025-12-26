namespace SmsService.Service.Dtos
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
    }
    public class SearchResult<T1, T2>
    {
        /// <summary>
        /// Tổng số bản ghi
        /// </summary>
        public int Total { get; set; }
        /// <summary>
        /// Tổng số trang
        /// </summary>
        public int TotalPage { get; set; }
        /// <summary>
        /// Đầu vào tìm kiếm
        /// </summary>
        public T2 Search { get; set; }
        /// <summary>
        /// Kết quả tìm kiếm
        /// </summary>
        public List<T1> Models { get; set; }
    }
    public class SearchSms : SearchModel
    {

    }
    public class SearchSmsTransaction : SearchModel
    {
        /// <summary>
        /// Số điện thoại nhận sms
        /// </summary>
        public string PhoneNumber { get; set; } = "";
        /// <summary>
        /// Thời điểm bắt đầu tìm kiếm theo thời gian gửi sms
        /// </summary>
        public DateTime? SendTimeFrom { get; set; } = null;
        /// <summary>
        /// Thời điểm kết thúc tìm kiếm theo thời gian gửi sms
        /// </summary>
        public DateTime? SendTimeTo { get; set; } = null;

    }
}
