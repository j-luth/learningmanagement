using LearningManagement.Models;

namespace LearningManagement.Menus;

public static class TeacherMenu
{
    public static void SelectInstructor()
    {
        MenuHelper.PrintHeader("Select Instructor");

        foreach (var i in AppData.Instructors)
            Console.WriteLine($"  [{i.Id}] {i.Name} ({i.Code}) — {i.YearsOfExperience} yrs experience");

        int id = MenuHelper.ReadInt("\nEnter instructor ID (0 to cancel): ");
        if (id == 0) return;

        var instructor = AppData.Instructors.Find(i => i.Id == id);
        if (instructor == null) { Console.WriteLine("Instructor not found."); MenuHelper.Pause(); return; }

        ShowTeacherMenu(instructor);
    }

    private static void ShowTeacherMenu(Instructor instructor)
    {
        while (true)
        {
            MenuHelper.PrintHeader($"Teacher: {instructor.Name}");
            var courses = AppData.Courses.Where(c => c.Instructor.Id == instructor.Id).ToList();

            if (courses.Count == 0)
            {
                Console.WriteLine("  No courses yet.");
            }
            else
            {
                var bySemester = courses.GroupBy(c => c.Semester).OrderBy(g => g.Key);
                foreach (var group in bySemester)
                {
                    Console.WriteLine($"\n  {group.Key}:");
                    foreach (var c in group.OrderBy(c => c.Code))
                        Console.WriteLine($"    [{c.Id}] {c.Code} — {c.Name} (Section {c.Section})");
                }
            }

            Console.WriteLine("\n  1. Add new course");
            Console.WriteLine("  2. Select course");
            Console.WriteLine("  3. Filter courses by semester");
            Console.WriteLine("  4. Back");

            int choice = MenuHelper.ReadInt("\nSelect: ");
            switch (choice)
            {
                case 1: AddCourse(instructor); break;
                case 2: SelectCourse(instructor); break;
                case 3: FilterBySemester(instructor); break;
                case 4: return;
                default: Console.WriteLine("Invalid choice."); break;
            }
        }
    }

    private static void AddCourse(Instructor instructor)
    {
        MenuHelper.PrintHeader("Add New Course");
        string code = MenuHelper.ReadString("Course code: ");
        string name = MenuHelper.ReadString("Course name: ");
        string desc = MenuHelper.ReadString("Description: ");
        string semester = MenuHelper.ReadString("Semester (e.g. Fall 2025): ");
        string section = MenuHelper.ReadString("Section (e.g. 001): ");

        var course = new Course(code, name, desc, semester, section, instructor);
        AppData.Courses.Add(course);
        Console.WriteLine($"\nCourse '{name}' created with ID {course.Id}.");
        MenuHelper.Pause();
    }

    private static void SelectCourse(Instructor instructor)
    {
        var courses = AppData.Courses.Where(c => c.Instructor.Id == instructor.Id).ToList();
        if (courses.Count == 0) { Console.WriteLine("No courses."); return; }

        int id = MenuHelper.ReadInt("Enter course ID (0 to cancel): ");
        if (id == 0) return;

        var course = courses.Find(c => c.Id == id);
        if (course == null) { Console.WriteLine("Course not found."); MenuHelper.Pause(); return; }

        CourseTeacherMenu.Show(instructor, course);
    }

    private static void FilterBySemester(Instructor instructor)
    {
        MenuHelper.PrintHeader("Filter by Semester");
        var courses = AppData.Courses.Where(c => c.Instructor.Id == instructor.Id).ToList();
        var semesters = courses.Select(c => c.Semester).Distinct().OrderBy(s => s).ToList();

        if (semesters.Count == 0) { Console.WriteLine("No courses."); MenuHelper.Pause(); return; }

        for (int i = 0; i < semesters.Count; i++)
            Console.WriteLine($"  {i + 1}. {semesters[i]}");

        int idx = MenuHelper.ReadInt("\nSelect semester (0 to cancel): ");
        if (idx <= 0 || idx > semesters.Count) return;

        string selected = semesters[idx - 1];
        Console.WriteLine($"\n  Courses for {selected}:");
        foreach (var c in courses.Where(c => c.Semester == selected).OrderBy(c => c.Code))
            Console.WriteLine($"    [{c.Id}] {c.Code} — {c.Name} (Section {c.Section})");

        MenuHelper.Pause();
    }
}
