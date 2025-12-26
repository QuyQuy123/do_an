using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityManagement.Models.DTOs.Client.Comment
{
    public class CommentClientDto
    {
        public Guid Id { get; set; }
        public string CustomerName { get; set; }
        public string ImageComment { get; set; }
        public string ProductName { get; set; }
        public string ProductId { get; set; }
        public string Content { get; set; }
        public string CategoryCode { get; set; }
        public string CategoryType { get; set; }
    }
}
