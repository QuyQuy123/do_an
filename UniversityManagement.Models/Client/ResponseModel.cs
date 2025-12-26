namespace UniversityManagement.Models.Client
{
    public class ResponseModel
    {
        public int Id { get; set; }
        public string Value { get; set; }
        public string Title { get; set; }
    }
    public class ErrorResponseModel
    {
        public int Code { get; set; }
        public string Value { get; set; }
        public string Title { get; set; }
        public string Hotline { get; set; }
        public string AmountHotline { get; set; }
    }
}
