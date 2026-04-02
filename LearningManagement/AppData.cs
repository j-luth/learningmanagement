using LearningManagement.Models;

namespace LearningManagement;

public static class AppData
{
    public static List<Student> Students { get; } = [];
    public static List<Instructor> Instructors { get; } = [];
    public static List<Course> Courses { get; } = [];

    static AppData()
    {
        var smith = new Instructor("Dr. Smith", "dsmith001", 10);
        var jones = new Instructor("Prof. Jones", "pjones001", 5);
        Instructors.Add(smith);
        Instructors.Add(jones);

        var alice = new Student("Alice Johnson", "ajohnson", "Junior");
        var bob = new Student("Bob Wilson", "bwilson", "Sophomore");
        var carol = new Student("Carol Davis", "cdavis", "Senior");
        Students.Add(alice);
        Students.Add(bob);
        Students.Add(carol);

        var intro = new Course("COP3330", "Introduction to OOP", "Fundamentals of object-oriented programming.", "Fall 2025", "001", smith);
        intro.Roster.Add(alice);
        intro.Roster.Add(bob);
        var a1 = new Assignment("Homework 1", "Basic C# syntax exercises.", 100, DateTime.Now.AddDays(7));
        intro.Assignments.Add(a1);
        var mod = new Module("Week 1: Getting Started");
        mod.Contents.Add(new ModulePage("Welcome to COP3330! Please review the syllabus."));
        mod.Contents.Add(new ModuleAssignment(a1));
        intro.Modules.Add(mod);
        Courses.Add(intro);

        var data = new Course("COP4870", "Learning Management Systems", "Design and build a learning management system.", "Spring 2026", "001", jones);
        data.Roster.Add(carol);
        Courses.Add(data);
    }
}
