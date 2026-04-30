using LMS.Core.Models;

namespace LMS.Core;

public static class AppData
{
    public static List<Student> Students { get; } = [];
    public static List<Instructor> Instructors { get; } = [];
    public static List<Course> Courses { get; } = [];
    public static List<Semester> Semesters { get; } = [];

    static AppData()
    {
        var smith = new Instructor("Dr. Smith", "dsmith001", 10);
        var jones = new Instructor("Prof. Jones", "pjones001", 5);
        Instructors.Add(smith);
        Instructors.Add(jones);

        var alice = new Student("Alice Johnson", "ajohnson", "Junior") { Email = "ajohnson@university.edu" };
        var bob = new Student("Bob Wilson", "bwilson", "Sophomore") { Email = "bwilson@university.edu" };
        var carol = new Student("Carol Davis", "cdavis", "Senior") { Email = "cdavis@university.edu" };
        Students.Add(alice);
        Students.Add(bob);
        Students.Add(carol);

        // Seed semesters with start/stop dates — ISSUE-54
        var fall25 = new Semester("Fall 2025", new DateTime(2025, 8, 25), new DateTime(2025, 12, 15));
        var spring26 = new Semester("Spring 2026", new DateTime(2026, 1, 12), new DateTime(2026, 5, 5));
        Semesters.Add(fall25);
        Semesters.Add(spring26);

        var intro = new Course("COP3330", "Introduction to OOP", "Fundamentals of object-oriented programming.", "Fall 2025", "001", smith);
        intro.Roster.Add(alice);
        intro.Roster.Add(bob);
        var a1 = new Assignment("Homework 1", "Basic C# syntax exercises.", 100, DateTime.Now.AddDays(7));
        intro.Assignments.Add(a1);
        var q1 = new Quiz("Quiz 1", "Short quiz on OOP concepts.", 50, DateTime.Now.AddDays(14), "What is encapsulation?");
        intro.Assignments.Add(q1);
        var mod = new Module("Week 1: Getting Started");
        mod.Contents.Add(new ModulePage("Welcome to COP3330! Please review the syllabus."));
        mod.Contents.Add(new ModuleAssignment(a1));
        intro.Modules.Add(mod);
        intro.Announcements.Add(new Announcement("Welcome!", "Welcome to Introduction to OOP. Please read the syllabus carefully."));
        Courses.Add(intro);

        var data = new Course("COP4870", "Learning Management Systems", "Design and build a learning management system.", "Spring 2026", "001", jones);
        data.Roster.Add(carol);
        Courses.Add(data);
    }
}
