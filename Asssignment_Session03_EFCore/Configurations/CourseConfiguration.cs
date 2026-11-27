using Asssignment_Session03_EFCore.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asssignment_Session03_EFCore.Configurations
{
    internal class CourseConfiguration : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            builder.HasKey(c => c.CourseId);
            builder.Property(c => c.PublishedDate).HasDefaultValueSql("GETDATE()"); 
            builder.Property(c => c.Title).IsRequired().HasMaxLength(100);
            builder.Property(c => c.Price).IsRequired().HasColumnType("decimal(18,2)");
            builder.Property(c => c.CourseLevel).IsRequired();
            builder.Property(c => c.IsPublished).IsRequired();
            //01 Relationships Between Course and Instructor, Categorie
            builder.HasOne(c => c.Instructor)
                .WithMany(i => i.Courses)
                .HasForeignKey(c => c.InstructorId);

            //02 Relationships Between Course and Categorie
            builder.HasOne(c => c.Categorie)
                .WithMany(cat => cat.Courses)
                .HasForeignKey(c => c.CategorieId);

            


        }
    
    }
}
