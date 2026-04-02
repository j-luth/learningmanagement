using LearningManagement.Models;

namespace LearningManagement.Menus;

public static class StudentMenu
{
    public static void SelectStudent()
    {
        MenuHelper.PrintHeader("Select Student");

        if (AppData.Students.Count == 0)
        {
            Console.WriteLine("No students in the system.");
            MenuHelper.Pause();
            return;
        }

        foreach (var s in AppData.Students)
            Console.WriteLine($"  [{s.Id}] {s.Name} ({s.Code}) — {s.Classification}");

        int id = MenuHelper.ReadInt("\nEnter student ID (0 to cancel): ");
        if (id == 0) return;

        var student = AppData.Students.Find(s => s.Id == id);
        if (student == null)
        {
            Console.WriteLine("Student not found.");
            MenuHelper.Pause();
            return;
        }

        ShowStudentMenu(student);
    }

    private static void ShowStudentMenu(Student student)
    {
        while (true)
        {
            MenuHelper.PrintHeader($"Student: {student.Name}");
            var enrolled = AppData.Courses.Where(c => c.Roster.Any(s => s.Id == student.Id)).ToList();

            if (enrolled.Count == 0)
            {
                Console.WriteLine("  You are not enrolled in any courses.");
            }
            else
            {
                Console.WriteLine("  Your courses:");
                foreach (var c in enrolled)
                    Console.WriteLine($"    [{c.Id}] {c.Code} — {c.Name} ({c.Semester}, Section {c.Section})");
            }

            Console.WriteLine("\n  1. Select a course");
            Console.WriteLine("  2. Back");

            int choice = MenuHelper.ReadInt("\nSelect: ");
            switch (choice)
            {
                case 1:
                    if (enrolled.Count == 0) { Console.WriteLine("No courses to select."); break; }
                    int courseId = MenuHelper.ReadInt("Enter course ID: ");
                    var course = enrolled.Find(c => c.Id == courseId);
                    if (course == null) Console.WriteLine("Course not found.");
                    else CourseStudentMenu.Show(student, course);
                    break;
                case 2:
                    return;
                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
        }
    }
}
