using LMS.Core.Models;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace API.LMS.Data;

// The singleton data store for the API — replaces AppData for the server side
// ISSUE-56/57: persistence via JSON files on disk
public class DataStore
{
    public List<Student> Students { get; private set; } = [];
    public List<Instructor> Instructors { get; private set; } = [];
    public List<Course> Courses { get; private set; } = [];
    public List<Semester> Semesters { get; private set; } = [];

    private readonly string _dataDir;

    private readonly JsonSerializerOptions _jsonOpts = new()
    {
        WriteIndented = true,
        ReferenceHandler = ReferenceHandler.IgnoreCycles,
        // include $type so polymorphic types (Quiz, ModulePage etc.) round-trip correctly
        DefaultIgnoreCondition = JsonIgnoreCondition.Never
    };

    public DataStore()
    {
        // Store data files next to the running binary
        _dataDir = Path.Combine(AppContext.BaseDirectory, "lms_data");
        Directory.CreateDirectory(_dataDir);

        if (!TryLoad())
            Seed();
    }

    // ---- Persistence -------------------------------------------------------

    private bool TryLoad()
    {
        var studentsFile = Path.Combine(_dataDir, "students.json");
        var instructorsFile = Path.Combine(_dataDir, "instructors.json");
        var coursesFile = Path.Combine(_dataDir, "courses.json");
        var semestersFile = Path.Combine(_dataDir, "semesters.json");

        // All files must exist for a valid saved state
        if (!File.Exists(studentsFile) || !File.Exists(instructorsFile) ||
            !File.Exists(coursesFile) || !File.Exists(semestersFile))
            return false;

        try
        {
            Students = JsonSerializer.Deserialize<List<Student>>(File.ReadAllText(studentsFile), _jsonOpts) ?? [];
            Instructors = JsonSerializer.Deserialize<List<Instructor>>(File.ReadAllText(instructorsFile), _jsonOpts) ?? [];
            Courses = JsonSerializer.Deserialize<List<Course>>(File.ReadAllText(coursesFile), _jsonOpts) ?? [];
            Semesters = JsonSerializer.Deserialize<List<Semester>>(File.ReadAllText(semestersFile), _jsonOpts) ?? [];

            // Make sure new IDs don't collide with loaded ones
            RecalibrateIds();
            return true;
        }
        catch
        {
            // If anything goes wrong loading, just start fresh
            return false;
        }
    }

    public void Save()
    {
        File.WriteAllText(Path.Combine(_dataDir, "students.json"), JsonSerializer.Serialize(Students, _jsonOpts));
        File.WriteAllText(Path.Combine(_dataDir, "instructors.json"), JsonSerializer.Serialize(Instructors, _jsonOpts));
        File.WriteAllText(Path.Combine(_dataDir, "courses.json"), JsonSerializer.Serialize(Courses, _jsonOpts));
        File.WriteAllText(Path.Combine(_dataDir, "semesters.json"), JsonSerializer.Serialize(Semesters, _jsonOpts));
    }

    // After loading from JSON, bump the static ID counters so new objects get fresh IDs
    private void RecalibrateIds()
    {
        if (Students.Count > 0) User.ResetCounter(Students.Max(s => s.Id) + 1);
        if (Instructors.Count > 0) User.ResetCounter(Instructors.Max(i => i.Id) + 1);
        if (Courses.Count > 0) Course.ResetCounter(Courses.Max(c => c.Id) + 1);
        if (Semesters.Count > 0) Semester.ResetCounter(Semesters.Max(s => s.Id) + 1);

        // Assignments and modules
        var allAssignments = Courses.SelectMany(c => c.Assignments).ToList();
        if (allAssignments.Count > 0) Assignment.ResetCounter(allAssignments.Max(a => a.Id) + 1);

        var allModules = Courses.SelectMany(c => c.Modules).ToList();
        if (allModules.Count > 0) Module.ResetCounter(allModules.Max(m => m.Id) + 1);

        var allSubmissions = allAssignments.SelectMany(a => a.Submissions).ToList();
        if (allSubmissions.Count > 0) Submission.ResetCounter(allSubmissions.Max(s => s.Id) + 1);
    }

    // ---- Seed Data ---------------------------------------------------------

    private void Seed()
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

        Save();
    }

    // ---- Helpers -----------------------------------------------------------

    public int NextStudentId() => Students.Count > 0 ? Students.Max(s => s.Id) + 1 : 1;
    public int NextCourseId() => Courses.Count > 0 ? Courses.Max(c => c.Id) + 1 : 1;
    public int NextSemesterId() => Semesters.Count > 0 ? Semesters.Max(s => s.Id) + 1 : 1;
}
