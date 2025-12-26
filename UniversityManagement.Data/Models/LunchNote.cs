using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityManagement.Data.Models.Base;

namespace UniversityManagement.Data.Models
{
    public class LunchNote : BasePersistentTrackedEntity
    {
        public Guid Id { get; set; }
        public Guid LunchRegistrationId { get; set; }
        public LunchRegistration LunchRegistration { get; set; }
        public DateTime? NoteDate { get; set; }
        public bool? IsPresent { get; set; }
        public string NoteText { get; set; }

    }
}
