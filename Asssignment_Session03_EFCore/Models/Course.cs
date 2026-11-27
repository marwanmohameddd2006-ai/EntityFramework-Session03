using Asssignment_Session03_EFCore.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asssignment_Session03_EFCore.Models
{
    internal class Course
    {
        public int CourseId { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public CourseLevel CourseLevel { get; set; }

        public DateTime ?PublishedDate { get; set; }
        public bool IsPublished { get; set; }


        //01 Relationships Between Course and Instructor, Categorie
        public Instructor Instructor { get; set; }
        public int InstructorId { get; set; }

        //02Relationships Between Course and Categorie
        public Categorie Categorie { get; set; }
        public int CategorieId { get; set; }

        //03 Relationships Between Course and Student
        public ICollection<StudentCourse> Students { get; set; } = new List<StudentCourse>();
    }
}
