namespace UniversityManagement.Models.Common
{
    public class ResponseResultModel
    {
        public string Code { get; set; }
        public string Message { get; set; }
        public bool Status { get; set; }
        public bool Active { get; set; }
        public object Item { get; set; }
    }
}
