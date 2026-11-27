using Asssignment_Session03_EFCore.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asssignment_Session03_EFCore.Models
{
    internal class Student
    {
        public int StudentId { get; set; }
        public string FullName { get; set; }
        public string EmailAddress { get; set; }
        public DateTime DayOfBirth { get; set; }
       

        public ICollection<StudentCourse> Courses { get; set; } = new List<StudentCourse>();
    }
}
