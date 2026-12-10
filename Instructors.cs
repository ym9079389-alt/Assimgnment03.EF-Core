using System;
using System.Collections.Generic;
using System.Text;

namespace Assimgnment03.EF_Core
{
    public class Instructors
    {
        
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? Bio { get; set; }
        public DateTime JoinedAt { get; set; }

        public ICollection<Course> Courses { get; set; } = new HashSet<Course>();
    }
}
