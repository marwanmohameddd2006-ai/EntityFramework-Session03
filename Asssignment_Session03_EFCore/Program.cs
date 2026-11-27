using Asssignment_Session03_EFCore.Contexts;
using Asssignment_Session03_EFCore.Enums;
using Asssignment_Session03_EFCore.Models;
using Microsoft.EntityFrameworkCore;

namespace Asssignment_Session03_EFCore
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            OnlineLearningContext onlineLearningContext01 = new OnlineLearningContext();

            #region Create

            #region Point 01
            ////Point 01: Add an instructor: Insert a new instructor and print the generated Id.

            //var inr = new Instructor()
            //{
            //    FullName = "John Doe",
            //    EmailAddress = "john.doe@example.com"
            //};

            //onlineLearningContext01.Add(inr);
            //await onlineLearningContext01.SaveChangesAsync();

            //Console.WriteLine($"Instructor added with ID: {inr.InstructorId}");
            #endregion

            #region Point 02
            ////02: Add a course: Insert a new course associated with an existing instructor and print the generated Id.

            //var FirstInstructorId = await onlineLearningContext01.Instructor.Select(i => i.InstructorId).FirstOrDefaultAsync();
            //var FirstCategorieId = await onlineLearningContext01.Categorie.Select(c => c.CategorieId).FirstOrDefaultAsync();

            //if (FirstInstructorId != 0 && FirstCategorieId != 0)
            //{
            //    var course = new Course()
            //    {
            //        Title = "Introduction to C#",
            //        Description = "Learn the basics of C# programming.",
            //        InstructorId = FirstInstructorId,
            //        CategorieId = FirstCategorieId
            //    };
            //    onlineLearningContext01.Add(course);
            //    await onlineLearningContext01.SaveChangesAsync();
            //    Console.WriteLine($"Course added with ID: {course.CourseId}");
            //}
            //else
            //{
            //    Console.WriteLine("No instructors or categories found to associate with the course.");
            //}
            #endregion

            #region Point 03
            //03 Add several students: Insert three students using one AddRange and one SaveChanges. Print their generated Ids.
            //var students = new List<Student>
            //{
            //    new Student { FullName = "Alice Smith", EmailAddress = "alice.smith@example.com" },
            //    new Student { FullName = "Bob Johnson", EmailAddress = "bob.johnson@example.com" },
            //    new Student { FullName = "Charlie Brown", EmailAddress = "charlie.brown@example.com" }
            //};

            //onlineLearningContext01.AddRange(students);
            //await onlineLearningContext01.SaveChangesAsync();

            //Console.WriteLine("Student Ids:");
            //foreach (var student in students)
            //{
            //    Console.WriteLine($" - (ID: {student.StudentId})");
            //}
            #endregion

            #region Point 04
            ////04 Enroll a student: The student and the course must exist, the course must be published, and the student must not be enrolled already. Otherwise print why the enrollment was refused
            //var FirstStudentId = await onlineLearningContext01.Student.Select(s => s.StudentId).FirstOrDefaultAsync();
            //var FirstCourseId = await onlineLearningContext01.Course.Select(c => c.CourseId).FirstOrDefaultAsync();

            //if (FirstStudentId != 0 && FirstCourseId != 0)
            //{
            //    var course = await onlineLearningContext01.Course.FindAsync(FirstCourseId);
            //    if (course != null && course.IsPublished) // Course exists and is published
            //    {
            //        var StudentCourseEnrollment = await onlineLearningContext01.StudentCourse
            //            .FirstOrDefaultAsync(SC => SC.StudentId == FirstStudentId && SC.CourseId == FirstCourseId);
            //        if (StudentCourseEnrollment == null) //Not enrolled yet
            //        {
            //            var enrollment = new StudentCourse
            //            {
            //                StudentId = FirstStudentId,
            //                CourseId = FirstCourseId,
            //                EnrollmentDate = DateTime.Now
            //            };
            //            onlineLearningContext01.Add(enrollment);
            //            await onlineLearningContext01.SaveChangesAsync();
            //            Console.WriteLine($"Student (ID: {FirstStudentId}) enrolled in Course (ID: {FirstCourseId}).");
            //        }
            //        else
            //        {
            //            Console.WriteLine("Enrollment refused: The student is already enrolled in this course.");
            //        }
            //    }
            //    else
            //    {
            //        Console.WriteLine("Enrollment refused: The course does not exist or is not published.");
            //    }
            //}
            //else
            //{
            //    Console.WriteLine("Enrollment refused: The student or the course does not exist.");
            //}
            #endregion

            #endregion

            #region Read
            #region Point 01
            ////01:Find a course: Get a course by Id using Find, then by title using FirstOrDefault. Print "not found" when the result is null.

            //// Find a course by Id using FindAsync
            //var CourseIdToFind = 1;
            //var courseById = await onlineLearningContext01.Course.FindAsync(CourseIdToFind);
            //if (courseById != null)
            //{
            //    Console.WriteLine($"Course found by ID: {courseById.CourseId}");
            //}
            //else
            //{
            //    Console.WriteLine("Course not found by ID.");
            //}

            //// Find a course by title using FirstOrDefault
            //var courseByTitle = onlineLearningContext01.Course.FirstOrDefault(c => c.Title == "C# Course");

            //if (courseByTitle != null)
            //{
            //    Console.WriteLine($"Course found by title: {courseByTitle}");
            //}
            //else
            //{
            //    Console.WriteLine("Course not found by title.");
            //} 
            #endregion

            #region Point 02
            ////02:Filter courses: Courses priced between two values, ordered by price descending. Print only the title, level and price.

            //var Courses = onlineLearningContext01.Course.Where(c => c.Price >= 20 && c.Price <= 100)
            //                                                 .OrderByDescending(c => c.Price)
            //                                                 .Select(c => new { c.Price, c.Title, c.CourseLevel })
            //                                                 .ToList();

            //if (Courses.Any())
            //{
            //    Console.WriteLine("Courses found in the specified price range:");
            //    foreach (var course in Courses)
            //    {
            //        Console.WriteLine($"Title: {course.Title}, Level: {course.CourseLevel}, Price: {course.Price}");
            //    }
            //}
            //else
            //{
            //    Console.WriteLine("No courses found in the specified price range.");
            //} 
            #endregion

            #region Point 03
            ////03:Sub-categories: Print the direct sub-categories of a given category, then print the top-level categories

            //int CategorieIdToFind = 1;
            //var subCategories = onlineLearningContext01.Categorie
            //    .Where(c => c.CategorieBaisId == CategorieIdToFind)
            //    .ToList();
            //if (!subCategories.Any())
            //{
            //    Console.WriteLine("No sub-categories found for the specified category.");
            //}
            //else
            //{
            //    Console.WriteLine($"Sub-categories of category ID {CategorieIdToFind}:");
            //    foreach (var subCategory in subCategories)
            //    {
            //        Console.WriteLine($"Sub-category: {subCategory.CategorieName}");
            //    }
            //}


            //var topLevelCategories = onlineLearningContext01.Categorie
            //    .Where(c => c.CategorieBaisId == null)
            //    .ToList();
            //if (!topLevelCategories.Any())
            //{
            //    Console.WriteLine("No top-level categories found.");
            //}
            //else
            //{
            //    Console.WriteLine("Top-level categories:");
            //    foreach (var topLevelCategory in topLevelCategories)
            //    {
            //        Console.WriteLine($"Top-level category: {topLevelCategory.CategorieName}");
            //    }
            //} 
            #endregion

            #region Point 04

            ////04 Course roster: Print how many students are enrolled in a course, then their names. Do it without joins: get the student Ids from the enrollments first, then get the students with Contains

            //var EnrollmentStudents = onlineLearningContext01.StudentCourse.Where(ec => ec.CourseId == 1).Select(ec => ec.StudentId).ToList();
            //var SudentIds = onlineLearningContext01.Student.Where(s => EnrollmentStudents.Contains(s.StudentId)).ToList();

            //if (SudentIds.Any())
            //{

            //    Console.WriteLine($"Number of enrolled students: {SudentIds.Count}");
            //    foreach (var student in SudentIds)
            //    {
            //        Console.WriteLine(student.FullName);
            //    }
            //}
            //else
            //{
            //    Console.WriteLine($"No Student Enrollment Yet");
            //} 
            #endregion

            #endregion

            #region Update
            #region Point 01
            ////01:Change a price: Load a course, change its price, and save.
            //var courseToUpdate = await onlineLearningContext01.Course.FirstOrDefaultAsync(c => c.CourseId == 1);
            //if(courseToUpdate != null)
            //{
            //    courseToUpdate.Price = 19.99m;
            //    await onlineLearningContext01.SaveChangesAsync();

            //    Console.WriteLine($"Current Price of Course (ID: {courseToUpdate.CourseId}): {courseToUpdate.Price}");
            //}
            //else
            //{
            //    Console.WriteLine("Course not found.");
            //} 
            #endregion

            #region Point 02
            ////02:Update progress: Find the enrollment by its composite key and set the new progress. At 100 set the status to Completed. Reject values outside 0–100.
            //var enrollmentToUpdate = await onlineLearningContext01.StudentCourse.FirstOrDefaultAsync(sc => sc.StudentId == 1 && sc.CourseId == 1);
            //if (enrollmentToUpdate != null)
            //{
            //    int newProgress = 100; // Example progress value
            //    if (newProgress >= 0 && newProgress <= 100)
            //    {
            //        enrollmentToUpdate.ProgressPercentage = newProgress;
            //        if (newProgress == 100)
            //        {
            //            enrollmentToUpdate.EnrollmentStatus = StatusEnrollment.Completed;
            //        }
            //        await onlineLearningContext01.SaveChangesAsync();
            //        Console.WriteLine($"Enrollment updated: Progress = {enrollmentToUpdate.ProgressPercentage}, Status = {enrollmentToUpdate.EnrollmentStatus}");
            //    }
            //    else
            //    {
            //        Console.WriteLine("Progress value must be between 0 and 100.");
            //    }
            //}
            //else
            //{
            //    Console.WriteLine("Enrollment not found.");
            //} 
            #endregion

            #region Point 03
            ////03 Publish a course: Set the published flag and the published date.
            //var CourseToUpdate = await onlineLearningContext01.Course.FirstOrDefaultAsync(c => c.CourseId == 1);
            //if (CourseToUpdate != null)
            //{
            //    CourseToUpdate.IsPublished = true;
            //    CourseToUpdate.PublishedDate = DateTime.Now;
            //    await onlineLearningContext01.SaveChangesAsync();
            //    Console.WriteLine($"Course (ID: {CourseToUpdate.CourseId}) is now published on {CourseToUpdate.PublishedDate}");
            //}
            //else
            //{
            //    Console.WriteLine("Course not found.");
            //}
            #endregion
            #endregion

            #region Delete
            #region Point 01
            ////01 Unenroll: Delete an enrollment using its composite key
            //var enrollmentTodelete = await onlineLearningContext01.StudentCourse.FirstOrDefaultAsync(sc => sc.StudentId == 1 && sc.CourseId == 1);
            //if (enrollmentTodelete != null)
            //{
            //    onlineLearningContext01.StudentCourse.Remove(enrollmentTodelete);
            //    await onlineLearningContext01.SaveChangesAsync();

            //}
            //else
            //{
            //    Console.WriteLine("Not Found Enrollment To Delete");
            //} 
            #endregion

            #region Point 02
            //02:Delete a category: First try to remove a category that still has sub-categories and catch the DbUpdateException, then print its message. After that, write a safe version that checks for sub-categories before deleting
            //var categorie = onlineLearningContext01.Categorie.FirstOrDefault(c =>c.CategorieId==1);

            ////UnSafe Version
            //if (categorie != null)
            //{
            //    try
            //    {
            //        onlineLearningContext01.Categorie.Remove(categorie);

            //        await onlineLearningContext01.SaveChangesAsync();

            //        Console.WriteLine("Category deleted successfully.");
            //    }
            //    catch (DbUpdateException ex)
            //    {
            //        Console.WriteLine($"Delete failed: {ex.Message}");
            //    }
            //}
            //else
            //{
            //    Console.WriteLine("Category not found.");
            //}


            //if (categorie == null)
            //{
            //    Console.WriteLine("Category not found.");
            //}
            //else
            //{
            //    bool hasSubCategories = await onlineLearningContext01.Categorie
            //        .AnyAsync(c => c.CategorieBaisId == 1);

            //    if (hasSubCategories)
            //    {
            //        Console.WriteLine("Cannot delete category because it has sub-categories.");
            //    }
            //    else
            //    {
            //        onlineLearningContext01.Categorie.Remove(categorie);

            //        await onlineLearningContext01.SaveChangesAsync();

            //        Console.WriteLine("Category deleted successfully.");
            //    }
            //} 
            #endregion

            #region Point 03
            //03 Delete a course: Delete a course that has enrollments. Print the number of its enrollments before and after, and explain in a comment why they were removed.

            //var EnrollmentCourseCountBefor = await onlineLearningContext01.StudentCourse.CountAsync(ec => ec.CourseId == 1);
            //var Course = await onlineLearningContext01.Course.FirstOrDefaultAsync(c => c.CourseId == 1);
            //if (Course != null)
            //{
            //    Console.WriteLine($"EnrollmentCourse Number Befor Delet{EnrollmentCourseCountBefor}");
            //    onlineLearningContext01.Course.Remove(Course);

            //    await onlineLearningContext01.SaveChangesAsync();

            //    // Enrollments are automatically deleted because of Cascade Delete.
            //    int EnrollmentCourseCountAfter = await onlineLearningContext01.StudentCourse
            //        .CountAsync(ec => ec.CourseId == 1);

            //    Console.WriteLine($"Enrollments after deletion: {EnrollmentCourseCountAfter}");
            //}
            //else
            //    Console.WriteLine("Course not found."); 
            #endregion

            #endregion


        }
    }
}
