using Asssignment_Session03_EFCore.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asssignment_Session03_EFCore.Models
{
    internal class StudentCourse
    {
        
        public DateTime EnrollmentDate { get; set; }
        public decimal ProgressPercentage { get; set; }
        public decimal ? finalGrade { get; set; }
        public StatusEnrollment EnrollmentStatus { get; set; }
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public Student Student { get; set; }
        public Course Course { get; set; }
    }
}
