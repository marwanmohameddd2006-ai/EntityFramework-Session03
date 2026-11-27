namespace Asssignment_Session03_EFCore.Models
{
    internal class Categorie
    {
        public int CategorieId { get; set; }//Pk
        public string CategorieName { get; set; }
        public string? Description { get; set; }

        //01 Relationships Between Categorie and CategorieBais
        public Categorie? CategorieBais { get; set; } 

        public int? CategorieBaisId { get; set; }//Fk 

        //02 Relationships Between Categorie and Course
        public ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}
