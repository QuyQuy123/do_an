using System;
using System.Collections.Generic;

namespace UniversityManagement.Models.Client
{
    public class UpdateStatusIndemnityModel
    {
        public int Id { get; set; }
        public string Status { get; set; }
        public string Note { get; set; }
    }
    public class UpdateTemplateModel
    {
        public int IndemnityId { get; set; }
        public List<Guid> Ids { get; set; }
        public List<Guid> OtherIds { get; set; }
    }
    public class UpdateTemplateString
    {
        public string FormData { get; set; }
    }
}
