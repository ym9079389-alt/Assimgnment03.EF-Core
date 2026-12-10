using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Assimgnment03.EF_Core
{
    internal class EnrollmentConfiguration : IEntityTypeConfiguration<Enrollment>
    {
        public void Configure(EntityTypeBuilder<Enrollment> builder)
        {
            
            builder.HasKey(e => new { e.StudentId, e.CourseId });

            builder.Property(e => e.EnrolledAt).IsRequired();
            builder.Property(e => e.ProgressPercentage).IsRequired().HasDefaultValue(0);
            builder.Property(e => e.FinalGrade).HasPrecision(5, 2);

            builder.Property(e => e.Status)
                   .IsRequired()
                   .HasConversion<string>()
                   .HasMaxLength(20);

        }
    }
}
