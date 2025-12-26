using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityManagement.Models.Class
{
    public class ClassModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public int? GradeId { get; set; }
        public string HomeRoomTeacherId { get; set; }
        public string HomeRoomTeacherName { get; set; }
    }
    public class ClassDetailModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public int? GradeId { get; set; }
        public string HomeRoomTeacherId { get; set; }
        public string HomeRoomTeacherName { get; set; }
        public string GradeName { get; set; }
    }
}
