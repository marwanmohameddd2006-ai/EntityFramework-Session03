using Asssignment_Session03_EFCore.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asssignment_Session03_EFCore.Configurations
{
    internal class InstructorConfiguration: IEntityTypeConfiguration<Instructor>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Instructor> builder)
        {
           builder.HasKey(i => i.InstructorId);
            builder.Property(i => i.JoinedDate).HasDefaultValueSql("GETDATE()");
            builder.Property(i => i.FullName).IsRequired().HasMaxLength(100);
            builder.Property(i => i.EmailAddress).IsRequired().HasMaxLength(100);
            //01 Relationships Between Instructor and Course
            builder.HasMany(i => i.Courses)
                .WithOne(c => c.Instructor)
                .HasForeignKey(c => c.InstructorId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    



    }
}
