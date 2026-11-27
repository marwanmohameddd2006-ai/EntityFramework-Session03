using Asssignment_Session03_EFCore.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Asssignment_Session03_EFCore.Configurations
{
    internal class CategorieConfiguration : IEntityTypeConfiguration<Categorie>
    {
        public void Configure(EntityTypeBuilder<Categorie> builder)
        {
            builder.HasKey(c => c.CategorieId);
            builder.Property(c => c.CategorieName).IsRequired().HasMaxLength(100);

            //01 Relationships Between Categorie and CategorieBais  
            builder.HasOne(c => c.CategorieBais)
                .WithMany()
                .HasForeignKey(c => c.CategorieBaisId)
                .OnDelete(DeleteBehavior.NoAction);

            //02 Relationships Between Categorie and Course
            builder.HasMany(c => c.Courses)
                .WithOne(co => co.Categorie)
                .HasForeignKey(c => c.CategorieId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    
    }
}
