using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityManagement.Models.News
{
    public class NewsModel
    {
        public Guid Id { get; set; }
        public string Code { get; set; }
       
        public string Title { get; set; }
        public string Content { get; set; }

        public bool Active { get; set; }

        public int? LocationDisplay { get; set; }

        public string Link { get; set; }

        public string BannerImage { get; set; }
    }
}
