using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityManagement.Data.Models.Base;

namespace UniversityManagement.Data.Models
{
    public class News : BasePersistentTrackedEntity
    {
        [Key]
        public Guid Id { get; set; }

        //[DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        [Required]
        [MaxLength, Column(TypeName = "NVARCHAR(255)")]
        public string Code { get; set; }
        [Required]
        [MaxLength, Column(TypeName = "NVARCHAR(1000)")]
        public string Title { get; set; }
        [MaxLength, Column(TypeName = "ntext")]
        public string Content { get; set; }

        [Required]
        public bool Active { get; set; }

        public int? LocationDisplay { get; set; }

        public string Link { get; set; }

        public string BannerImage { get; set; }
    }
}
