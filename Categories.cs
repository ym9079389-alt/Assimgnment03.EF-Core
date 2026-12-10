using System;
using System.Collections.Generic;
using System.Text;

namespace Assimgnment03.EF_Core
{
    public class Categories
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }

        public int? ParentCategoryId { get; set; }
        public Categories? ParentCategory { get; set; }
        public ICollection<Categories> SubCategories { get; set; } = new HashSet<Categories>();
        public ICollection<Course> Courses { get; set; } = new HashSet<Course>();
    }
}
