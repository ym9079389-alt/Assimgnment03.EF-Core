using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Assimgnment03.EF_Core
{
    public class Enrollment
    {
        public int CourseId { get; set; }
        public Course? Course { get; set; }
        public int StudentId { get; set; }
        public Student? Student { get; set; }

        public DateTime EnrolledAt { get; set; }
        public int ProgressPercentage { get; set; }
        public Enums.EnrollmentStatus Status { get; set; }
        public decimal? FinalGrade { get; set; }
    }
}
