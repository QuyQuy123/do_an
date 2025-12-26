using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityManagement.Models.Note
{
    public class NoteRequestModel
    {
        public int ClassScheduleId { get; set; }
        public List<NoteModel> NoteList { get; set; }
       
    }
    public class NoteModel
    {
        public string StudentId { get; set; }
        public bool? IsPresent { get; set; }
        public string NoteText { get; set; }
    }
}
