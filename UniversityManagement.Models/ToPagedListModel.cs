using System.Collections.Generic;

namespace UniversityManagement.Models
{
    public class ToPagedListModel<T>
    {
        public IEnumerable<T> Models { get; set; }
        public int Total { get; set; }
    }
}
