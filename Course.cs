using System;
using System.Collections.Generic;
using System.Text;

namespace Assimgnment03.EF_Core
{
    public class Course
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public Enums.CourseLevel Level { get; set; }
        public bool IsPublished { get; set; } = false;
        public DateTime? PublishedAt { get; set; }

        public int InstructorId { get; set; }
        public Instructors? Instructor { get; set; }
        public int CategoryId { get; set; }
        public Categories? Category { get; set; }

        public ICollection<Enrollment> Enrollments { get; set; } = new HashSet<Enrollment>();
    }
}
