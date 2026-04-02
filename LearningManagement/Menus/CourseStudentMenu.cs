using LearningManagement.Models;

namespace LearningManagement.Menus;

public static class CourseStudentMenu
{
    public static void Show(Student student, Course course)
    {
        while (true)
        {
            MenuHelper.PrintHeader($"{course.Code} — {course.Name}");
            Console.WriteLine($"  {course.Description}");
            Console.WriteLine($"  Semester: {course.Semester}  |  Section: {course.Section}");
            Console.WriteLine();
            Console.WriteLine("  1. View modules and content");
            Console.WriteLine("  2. View assignments");
            Console.WriteLine("  3. View other students");
            Console.WriteLine("  4. View course schedule");
            Console.WriteLine("  5. Submit an assignment");
            Console.WriteLine("  6. View my grades");
            Console.WriteLine("  7. Unenroll from this course");
            Console.WriteLine("  8. Back");

            int choice = MenuHelper.ReadInt("\nSelect: ");
            switch (choice)
            {
                case 1: ViewModules(course); break;
                case 2: ViewAssignments(course); break;
                case 3: ViewStudents(student, course); break;
                case 4: ViewSchedule(course); break;
                case 5: SubmitAssignment(student, course); break;
                case 6: ViewGrades(student, course); break;
                case 7:
                    if (Unenroll(student, course)) return;
                    break;
                case 8: return;
                default: Console.WriteLine("Invalid choice."); break;
            }
        }
    }

    private static void ViewModules(Course course)
    {
        MenuHelper.PrintHeader("Modules");
        if (course.Modules.Count == 0) { Console.WriteLine("  No modules."); MenuHelper.Pause(); return; }

        foreach (var m in course.Modules)
        {
            Console.WriteLine($"\n  [{m.Id}] {m.Name}");
            if (m.Contents.Count == 0)
                Console.WriteLine("    (no content)");
            else
                foreach (var c in m.Contents)
                    Console.WriteLine($"    • {c.Describe()}");
        }
        MenuHelper.Pause();
    }

    private static void ViewAssignments(Course course)
    {
        MenuHelper.PrintHeader("Assignments");
        if (course.Assignments.Count == 0) { Console.WriteLine("  No assignments."); MenuHelper.Pause(); return; }

        foreach (var a in course.Assignments)
            Console.WriteLine($"  [{a.Id}] {a.Name} — Due: {a.DueDate:MM/dd/yyyy}, Points: {a.AvailablePoints}\n       {a.Description}");

        MenuHelper.Pause();
    }

    private static void ViewStudents(Student self, Course course)
    {
        MenuHelper.PrintHeader("Students in Course");
        var others = course.Roster.Where(s => s.Id != self.Id).ToList();
        if (others.Count == 0) { Console.WriteLine("  No other students."); MenuHelper.Pause(); return; }
        foreach (var s in others)
            Console.WriteLine($"  {s.Name} ({s.Code}) — {s.Classification}");
        MenuHelper.Pause();
    }

    private static void ViewSchedule(Course course)
    {
        MenuHelper.PrintHeader("Course Schedule");
        if (course.Assignments.Count == 0) { Console.WriteLine("  No assignments scheduled."); MenuHelper.Pause(); return; }

        foreach (var a in course.Assignments.OrderBy(a => a.DueDate))
            Console.WriteLine($"  {a.DueDate:MM/dd/yyyy}  {a.Name} ({a.AvailablePoints} pts)");

        MenuHelper.Pause();
    }

    private static void SubmitAssignment(Student student, Course course)
    {
        MenuHelper.PrintHeader("Submit Assignment");
        if (course.Assignments.Count == 0) { Console.WriteLine("  No assignments available."); MenuHelper.Pause(); return; }

        foreach (var a in course.Assignments)
        {
            var existing = a.Submissions.Find(s => s.StudentId == student.Id);
            string status = existing != null ? " [submitted]" : "";
            Console.WriteLine($"  [{a.Id}] {a.Name}{status}");
        }

        int id = MenuHelper.ReadInt("\nEnter assignment ID (0 to cancel): ");
        if (id == 0) return;

        var assignment = course.Assignments.Find(a => a.Id == id);
        if (assignment == null) { Console.WriteLine("Assignment not found."); MenuHelper.Pause(); return; }

        string content = MenuHelper.ReadString("Enter your submission: ");
        if (string.IsNullOrWhiteSpace(content)) { Console.WriteLine("Submission cannot be empty."); MenuHelper.Pause(); return; }

        var existing2 = assignment.Submissions.Find(s => s.StudentId == student.Id);
        if (existing2 != null)
        {
            existing2.Content = content;
            existing2.SubmissionDate = DateTime.Now;
            Console.WriteLine("Submission updated.");
        }
        else
        {
            assignment.Submissions.Add(new Submission(student.Id, assignment.Id, content));
            Console.WriteLine("Submission recorded.");
        }
        MenuHelper.Pause();
    }

    private static void ViewGrades(Student student, Course course)
    {
        MenuHelper.PrintHeader($"My Grades — {course.Code}");

        foreach (var a in course.Assignments)
        {
            var sub = a.Submissions.Find(s => s.StudentId == student.Id);
            if (sub == null)
            {
                Console.WriteLine($"  {a.Name}: Not submitted");
            }
            else if (!sub.PointsEarned.HasValue)
            {
                Console.WriteLine($"  {a.Name}: Submitted — Not graded yet");
            }
            else
            {
                double pct = sub.PointsEarned.Value / a.AvailablePoints * 100;
                Console.WriteLine($"  {a.Name}: {sub.PointsEarned:F1} / {a.AvailablePoints} pts ({pct:F1}%)");
                if (!string.IsNullOrEmpty(sub.GradeComment))
                    Console.WriteLine($"    Comment: {sub.GradeComment}");
            }
        }

        double overall = course.CalculateCourseGrade(student.Id);
        Console.WriteLine($"\n  Overall: {overall:F1}%");
        MenuHelper.Pause();
    }

    private static bool Unenroll(Student student, Course course)
    {
        Console.Write($"\nUnenroll from {course.Name}? (y/n): ");
        if (Console.ReadLine()?.Trim().ToLower() != "y") return false;
        course.Roster.RemoveAll(s => s.Id == student.Id);
        Console.WriteLine("You have been unenrolled.");
        MenuHelper.Pause();
        return true;
    }
}
