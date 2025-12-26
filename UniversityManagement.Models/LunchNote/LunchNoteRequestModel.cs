using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityManagement.Models.LunchNote
{
    public class LunchNoteRequestModel
    {
        public string NoteDate { get; set; }
        public List<LunchRegistrationNoteModel> LunchRegistrationNoteList {  get; set; }
    }

    public class LunchRegistrationNoteModel
    {
        public Guid LunchRegistrationId {  get; set; }
        public string Note {  get; set; }
    }
}
