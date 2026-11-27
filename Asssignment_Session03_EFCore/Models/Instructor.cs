using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asssignment_Session03_EFCore.Models
{
    internal class Instructor
    {
        public int InstructorId { get; set; }
        public string FullName { get; set; }
        public string EmailAddress { get; set; }
        public string? Bio { get; set; }
        public DateTime JoinedDate { get; set; }

        //01 Relationships Between Instructor and Course
        public ICollection<Course> Courses { get; set; } = new List<Course>();

    }
}
