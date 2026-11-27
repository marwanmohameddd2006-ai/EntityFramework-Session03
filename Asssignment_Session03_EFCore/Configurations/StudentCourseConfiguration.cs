using Asssignment_Session03_EFCore.Enums;
using Asssignment_Session03_EFCore.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace Asssignment_Session03_EFCore.Configurations
{
    internal class StudentCourseConfiguration : IEntityTypeConfiguration<StudentCourse>
    {
        public void Configure(EntityTypeBuilder<StudentCourse> builder)
        {
            builder.HasKey(sc => new { sc.StudentId, sc.CourseId });
            builder.Property(sc => sc.EnrollmentDate).HasDefaultValueSql("GETDATE()");
            builder.Property(sc => sc.ProgressPercentage).IsRequired().HasColumnType("decimal(10,2)");
            builder.Property(sc => sc.finalGrade).HasColumnType("decimal(5,2)");
            builder.Property(sc => sc.EnrollmentStatus).IsRequired();

            builder.ToTable(t => t.HasCheckConstraint
            (
                "CK_Enrollment_Progress",
                "[ProgressPercentage] >= 0 AND [ProgressPercentage] <= 100"
            ));

            builder.HasOne(sc => sc.Student)
                .WithMany(s => s.Courses)
                .HasForeignKey(sc => sc.StudentId);

            builder.HasOne(sc => sc.Course)
                .WithMany(c => c.Students)
                .HasForeignKey(sc => sc.CourseId);
        }
    }
}
