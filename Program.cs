using Microsoft.EntityFrameworkCore;
using static Assimgnment03.EF_Core.Enums;

namespace Assimgnment03.EF_Core
{
    internal class Program
    {
        static void Main(string[] args)
        {
            EF_CoreDbContext context = new EF_CoreDbContext();
            context.Database.Migrate();

            #region Create
            int instructorId = AddInstructor(context, "Youssef Abdelmged", "youssef@learn.com", "Cloud engineer");
            int courseId = AddCourse(context, "C#", "Learn C#", 100, CourseLevel.Beginner, instructorId, 5);
            List<int> studentIds = AddStudents(context);
            EnrollStudent(context, studentIds[0], courseId);
            #endregion
            #region Read
            FindCourse(context, 1, "EF Core Deep Dive");
            FindCourse(context, 999, "Not A Real Title");
            FilterCourses(context, 300m, 1000m);
            PrintSubCategories(context, 1);
            PrintTopLevelCategories(context);
            PrintCourseRoster(context, 1);
            #endregion
            #region Update
            ChangePrice(context, courseId, 650m);
            PublishCourse(context, courseId);
            PublishCourse(context, 4);
            UpdateProgress(context, 1, 1, 75);
            UpdateProgress(context, 1, 1, 100);   
            UpdateProgress(context, 1, 1, 150);   
            UpdateProgress(context, 55, 1, 50);   
            #endregion

            EnrollStudent(context, studentIds[0], courseId);   
            EnrollStudent(context, studentIds[0], courseId);   
            EnrollStudent(context, 999, courseId);                
            EnrollStudent(context, studentIds[1], 999);        
            UnpublishedEnrollDemo(context);                       
            Unenroll(context, 1, 2);
            Unenroll(context, 1, 2);              


            DeleteCategoryUnsafe(context, 1);     
            DeleteCategorySafe(context, 1);       
            DeleteCategorySafe(context, CreateTempCategory(context));
            DeleteCourseWithEnrollments(context, 1);

        }
        static int AddInstructor(EF_CoreDbContext context, string name, string email, string? bio)
        {
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email))
            {
                Console.WriteLine("Instructor name and email are required.");
                return 0;
            }
            if (context.Instructors.Any(i => i.Email == email))
            {
                Console.WriteLine($"An instructor with email {email} already exists.");
                return -1;
            }
            var instructor = new Instructors { FullName = name, Email = email, Bio = bio, JoinedAt = DateTime.Now };
            context.Instructors.Add(instructor);
            context.SaveChanges();
            Console.WriteLine($"Instructor added with ID: {instructor.Id}");
            return instructor.Id;
        }
        static int AddCourse(EF_CoreDbContext context, string title, string? description, decimal price, CourseLevel level, int instructorId, int categoryId)
        {
            if(!context.Categories.Any(c => c.Id == categoryId))
            {
                Console.WriteLine($"A category with ID {categoryId} does not exist.");
                return -1;
            }
            if(!context.Instructors.Any(i => i.Id == instructorId))
            {
                Console.WriteLine($"No instructor found with ID {instructorId}.");
                return -2;
            }
            if (price < 0)
            {
                Console.WriteLine("price cannot be negative.");
                return 0;
            }

            var course = new Course { Title = title, Description = description, Price = price, Level = level, InstructorId = instructorId, CategoryId = categoryId };
            context.Courses.Add(course);
            context.SaveChanges();

            Console.WriteLine($"Course '{course.Title}' added. Generated Id = {course.Id}");
            return course.Id;
        }
        static List<int> AddStudents(EF_CoreDbContext context)
        {
            var students = new List<Student>
            {
                new() { FullName = "Khaled Nabil", Email = $"khaled@gmail.com", DateOfBirth = new DateTime(2004, 1, 20) },
                new() { FullName = "Nour Adel",    Email = $"nour@gmail.com",    DateOfBirth = new DateTime(2005, 6, 8) },
                new() { FullName = "Hana Tarek",   Email = $"hana@gmail.com",   DateOfBirth = new DateTime(2006, 11, 30) }
            };
            context.Students.AddRange(students);
            context.SaveChanges();

            foreach (var s in students)
                Console.WriteLine($"Student '{s.FullName}' added. Generated Id = {s.Id}");

            return students.Select(s => s.Id).ToList();
        }
        static void EnrollStudent(EF_CoreDbContext context, int studentId, int courseId)
        {
            var student = context.Students.Find(studentId);
            if (student == null)
            {
                Console.WriteLine($"Enrollment refused: student {studentId} not found.");
                return;
            }

            var course = context.Courses.Find(courseId);
            if (course == null)
            {
                Console.WriteLine($"Enrollment refused: course {courseId} not found.");
                return;
            }

            if(!course.IsPublished)
            {
                Console.WriteLine($"Enrollment refused: course {courseId} is not published.");
                return;
            }

            if(context.Enrollments.Find(studentId, courseId) != null)
            {
                Console.WriteLine($"Enrollment refused: '{student.FullName}' is already enrolled in '{course.Title}'.");
                return;
            }

            context.Enrollments.Add(new Enrollment
            {StudentId = studentId, CourseId = courseId, EnrolledAt = DateTime.Now, ProgressPercentage = 0, Status = EnrollmentStatus.Active });
            context.SaveChanges();

            Console.WriteLine($"'{student.FullName}' enrolled in '{course.Title}'.");
        }
        static void UnpublishedEnrollDemo(EF_CoreDbContext context)
        {
            int id = AddCourse(context, "Draft Course", null, 10m, CourseLevel.Beginner, 1, 1);
            EnrollStudent(context, 1, id);
        }
        static void FindCourse(EF_CoreDbContext context, int id, string title)
        {
            var byId = context.Courses.Find(id);
            Console.WriteLine(byId == null? $"Course with Id {id}: not found" : $"Course with Id {id}: {byId.Title}");

            var byTitle = context.Courses.FirstOrDefault(c => c.Title == title);
            Console.WriteLine(byTitle == null? $"Course with title '{title}': not found" : $"Course with title '{title}': Id = {byTitle.Id}");
        }
        static void FilterCourses(EF_CoreDbContext context, decimal min, decimal max)
        {
            if (min > max)
            {
                Console.WriteLine("Invalid range");
                return;
            }

            var courses = context.Courses.Where(c => c.Price >= min && c.Price <= max)
                                         .OrderByDescending(c => c.Price)
                                         .Select(c => new { c.Title, c.Level, c.Price })
                                         .ToList();
            if (courses.Count == 0)
                Console.WriteLine("(none)");
            foreach (var c in courses)
                Console.WriteLine($"  {c.Title} | {c.Level} | {c.Price:N2}");
        }
        static void PrintSubCategories(EF_CoreDbContext context, int parentId)
        {
            var parent = context.Categories.Find(parentId);
            if (parent == null)
            {
                Console.WriteLine($"Category {parentId} not found.");
                return;
            }

            var subs = context.Categories.Where(c => c.ParentCategoryId == parentId).ToList();
            Console.WriteLine($"\nDirect sub-categories of '{parent.Name}':");
            if (subs.Count == 0) Console.WriteLine("  (none)");
            foreach (var s in subs)
                Console.WriteLine($"  {s.Id} - {s.Name}");
        }
        static void PrintTopLevelCategories(EF_CoreDbContext context)
        {
            var tops = context.Categories.Where(c => c.ParentCategoryId == null).ToList();
            Console.WriteLine("\nTop-level categories:");
            foreach (var c in tops)
                Console.WriteLine($"  {c.Id} - {c.Name}");
        }
        static void PrintCourseRoster(EF_CoreDbContext context, int courseId)
        {
            var course = context.Courses.Find(courseId);
            if (course == null)
            {
                Console.WriteLine($"Course {courseId} not found.");
                return;
            }

            var studentIds = context.Enrollments
                .Where(e => e.CourseId == courseId)
                .Select(e => e.StudentId)
                .ToList();

            var students = context.Students
                .Where(s => studentIds.Contains(s.Id))
                .ToList();

            Console.WriteLine($"\nCourse '{course.Title}' has {studentIds.Count} enrolled student(s):");
            foreach (var s in students)
                Console.WriteLine($"  {s.FullName}");
        }
        static void ChangePrice(EF_CoreDbContext context, int courseId, decimal newPrice)
        {
            var course = context.Courses.Find(courseId);
            if (course == null)
            {
                Console.WriteLine($"Course {courseId} not found.");
                return;
            }
            if (newPrice < 0)
            {
                Console.WriteLine("Price cannot be negative.");
                return;
            }

            decimal old = course.Price;
            course.Price = newPrice;
            context.SaveChanges();
            Console.WriteLine($"Price of '{course.Title}' changed from {old:N2} to {newPrice:N2}.");
        }
        static void UpdateProgress(EF_CoreDbContext context, int studentId, int courseId, int progress)
        {
            if (progress < 0 || progress > 100)
            {
                Console.WriteLine($"Invalid progress {progress}. It must be between 0 and 100.");
                return;
            }

            var enrollment = context.Enrollments.Find(studentId, courseId);
            if (enrollment == null)
            {
                Console.WriteLine($"Enrollment (student {studentId}, course {courseId}) not found.");
                return;
            }

            enrollment.ProgressPercentage = progress;
            if (progress == 100)
                enrollment.Status = EnrollmentStatus.Completed;

            context.SaveChanges();
            Console.WriteLine($"Progress updated to {progress}% (status: {enrollment.Status}).");
        }
        static void PublishCourse(EF_CoreDbContext context, int courseId)
        {
            var course = context.Courses.Find(courseId);
            if (course == null)
            {
                Console.WriteLine($"Course {courseId} not found.");
                return;
            }
            if (course.IsPublished)
            {
                Console.WriteLine($"Course '{course.Title}' is already published.");
                return;
            }

            course.IsPublished = true;
            course.PublishedAt = DateTime.Now;
            context.SaveChanges();
            Console.WriteLine($"Course '{course.Title}' published at {course.PublishedAt:yyyy-MM-dd HH:mm}.");
        }
        static void Unenroll(EF_CoreDbContext context, int studentId, int courseId)
        {
            var enrollment = context.Enrollments.Find(studentId, courseId);
            if (enrollment == null)
            {
                Console.WriteLine($"Enrollment (student {studentId}, course {courseId}) not found.");
                return;
            }

            context.Enrollments.Remove(enrollment);
            context.SaveChanges();
            Console.WriteLine($"Student {studentId} unenrolled from course {courseId}.");
        }
        static void DeleteCategoryUnsafe(EF_CoreDbContext context, int categoryId)
        {
            var category = context.Categories.Find(categoryId);
            if (category == null)
            {
                Console.WriteLine($"Category {categoryId} not found.");
                return;
            }

            try
            {
                context.Categories.Remove(category);
                context.SaveChanges();
                Console.WriteLine("Category deleted.");
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine("Unsafe delete failed (DbUpdateException):");
                Console.WriteLine($"  {ex.Message}");
                if (ex.InnerException != null)
                    Console.WriteLine($"  Inner: {ex.InnerException.Message}");

                context.ChangeTracker.Clear();
            }
        }
        static void DeleteCategorySafe(EF_CoreDbContext context, int categoryId)
        {
            var category = context.Categories.Find(categoryId);
            if (category == null)
            {
                Console.WriteLine($"Category {categoryId} not found.");
                return;
            }

            if (context.Categories.Any(c => c.ParentCategoryId == categoryId))
            {
                Console.WriteLine($"Cannot delete '{category.Name}': it still has sub-categories.");
                return;
            }
            if (context.Courses.Any(c => c.CategoryId == categoryId))
            {
                Console.WriteLine($"Cannot delete '{category.Name}': it still has courses.");
                return;
            }

            context.Categories.Remove(category);
            context.SaveChanges();
            Console.WriteLine($"Category '{category.Name}' deleted safely.");
        }
        static int CreateTempCategory(EF_CoreDbContext context)
        {
            var temp = new Categories { Name = "Temp Category" };
            context.Categories.Add(temp);
            context.SaveChanges();
            return temp.Id;
        }
        static void DeleteCourseWithEnrollments(EF_CoreDbContext context, int courseId)
        {
            var course = context.Courses.Find(courseId);
            if (course == null)
            {
                Console.WriteLine($"Course {courseId} not found.");
                return;
            }

            int before = context.Enrollments.Count(e => e.CourseId == courseId);
            Console.WriteLine($"\nEnrollments of '{course.Title}' before delete: {before}");

            context.Courses.Remove(course);
            context.SaveChanges();

            int after = context.Enrollments.Count(e => e.CourseId == courseId);
            Console.WriteLine($"Enrollments of '{course.Title}' after delete: {after}");
        }
    }
}
