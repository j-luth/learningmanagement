using LearningManagement.Models;

namespace LearningManagement.Menus;

public static class CourseTeacherMenu
{
    public static void Show(Instructor instructor, Course course)
    {
        while (true)
        {
            MenuHelper.PrintHeader($"{course.Code} — {course.Name}");
            Console.WriteLine($"  {course.Description}");
            Console.WriteLine($"  Semester: {course.Semester}  |  Section: {course.Section}  |  Students: {course.Roster.Count}");
            Console.WriteLine();
            Console.WriteLine("  1. Update description");
            Console.WriteLine("  2. Manage roster");
            Console.WriteLine("  3. Manage assignments");
            Console.WriteLine("  4. Manage modules");
            Console.WriteLine("  5. Grade submissions");
            Console.WriteLine("  6. Manage assignment groups");
            Console.WriteLine("  7. Copy course");
            Console.WriteLine("  8. Delete course");
            Console.WriteLine("  9. Back");

            int choice = MenuHelper.ReadInt("\nSelect: ");
            switch (choice)
            {
                case 1: UpdateDescription(course); break;
                case 2: ManageRoster(course); break;
                case 3: ManageAssignments(course); break;
                case 4: ManageModules(course); break;
                case 5: GradeSubmissions(course); break;
                case 6: ManageAssignmentGroups(course); break;
                case 7: CopyCourse(instructor, course); break;
                case 8:
                    if (DeleteCourse(course)) return;
                    break;
                case 9: return;
                default: Console.WriteLine("Invalid choice."); break;
            }
        }
    }

    // ── Description ──────────────────────────────────────────────────────────

    private static void UpdateDescription(Course course)
    {
        MenuHelper.PrintHeader("Update Description");
        Console.WriteLine($"  Current: {course.Description}");
        string newDesc = MenuHelper.ReadString("New description: ");
        if (!string.IsNullOrWhiteSpace(newDesc))
        {
            course.Description = newDesc;
            Console.WriteLine("Description updated.");
        }
        MenuHelper.Pause();
    }

    // ── Roster ───────────────────────────────────────────────────────────────

    private static void ManageRoster(Course course)
    {
        while (true)
        {
            MenuHelper.PrintHeader("Manage Roster");
            Console.WriteLine($"  Enrolled students ({course.Roster.Count}):");
            foreach (var s in course.Roster)
                Console.WriteLine($"    [{s.Id}] {s.Name} ({s.Code}) — {s.Classification}");

            Console.WriteLine("\n  1. Enroll a student");
            Console.WriteLine("  2. Unenroll a student");
            Console.WriteLine("  3. Back");

            int choice = MenuHelper.ReadInt("\nSelect: ");
            switch (choice)
            {
                case 1: EnrollStudent(course); break;
                case 2: UnenrollStudent(course); break;
                case 3: return;
                default: Console.WriteLine("Invalid choice."); break;
            }
        }
    }

    private static void EnrollStudent(Course course)
    {
        MenuHelper.PrintHeader("Enroll Student");
        Console.WriteLine("  Existing students:");
        foreach (var s in AppData.Students)
        {
            bool enrolled = course.Roster.Any(r => r.Id == s.Id);
            Console.WriteLine($"    [{s.Id}] {s.Name} ({s.Code}){(enrolled ? " [enrolled]" : "")}");
        }

        Console.WriteLine("\n  0. Add a new student to the system");
        int id = MenuHelper.ReadInt("Enter student ID (0 to create new): ");

        Student? student;
        if (id == 0)
        {
            string name = MenuHelper.ReadString("Name: ");
            string code = MenuHelper.ReadString("Student ID (code): ");
            string classification = MenuHelper.ReadString("Classification (Freshman/Sophomore/Junior/Senior): ");
            student = new Student(name, code, classification);
            AppData.Students.Add(student);
            Console.WriteLine($"Student '{name}' added with ID {student.Id}.");
        }
        else
        {
            student = AppData.Students.Find(s => s.Id == id);
            if (student == null) { Console.WriteLine("Student not found."); MenuHelper.Pause(); return; }
        }

        if (course.Roster.Any(r => r.Id == student.Id))
        {
            Console.WriteLine("Student is already enrolled.");
        }
        else
        {
            course.Roster.Add(student);
            Console.WriteLine($"{student.Name} enrolled.");
        }
        MenuHelper.Pause();
    }

    private static void UnenrollStudent(Course course)
    {
        if (course.Roster.Count == 0) { Console.WriteLine("No students enrolled."); MenuHelper.Pause(); return; }
        int id = MenuHelper.ReadInt("Enter student ID to unenroll (0 to cancel): ");
        if (id == 0) return;

        var student = course.Roster.Find(s => s.Id == id);
        if (student == null) { Console.WriteLine("Student not found in roster."); MenuHelper.Pause(); return; }

        course.Roster.RemoveAll(s => s.Id == id);
        Console.WriteLine($"{student.Name} unenrolled.");
        MenuHelper.Pause();
    }

    // ── Assignments ───────────────────────────────────────────────────────────

    private static void ManageAssignments(Course course)
    {
        while (true)
        {
            MenuHelper.PrintHeader("Manage Assignments");
            if (course.Assignments.Count == 0)
                Console.WriteLine("  No assignments.");
            else
                foreach (var a in course.Assignments)
                    Console.WriteLine($"  [{a.Id}] {a.Name} — Due: {a.DueDate:MM/dd/yyyy}, {a.AvailablePoints} pts");

            Console.WriteLine("\n  1. Add assignment");
            Console.WriteLine("  2. Edit assignment");
            Console.WriteLine("  3. Delete assignment");
            Console.WriteLine("  4. Back");

            int choice = MenuHelper.ReadInt("\nSelect: ");
            switch (choice)
            {
                case 1: AddAssignment(course); break;
                case 2: EditAssignment(course); break;
                case 3: DeleteAssignment(course); break;
                case 4: return;
                default: Console.WriteLine("Invalid choice."); break;
            }
        }
    }

    private static void AddAssignment(Course course)
    {
        MenuHelper.PrintHeader("Add Assignment");
        string name = MenuHelper.ReadString("Name: ");
        string desc = MenuHelper.ReadString("Description: ");
        double points = MenuHelper.ReadDouble("Available points: ");
        DateTime due = MenuHelper.ReadDate("Due date");

        var assignment = new Assignment(name, desc, points, due);
        course.Assignments.Add(assignment);
        Console.WriteLine($"Assignment '{name}' added with ID {assignment.Id}.");
        MenuHelper.Pause();
    }

    private static void EditAssignment(Course course)
    {
        if (course.Assignments.Count == 0) { Console.WriteLine("No assignments."); return; }
        int id = MenuHelper.ReadInt("Enter assignment ID to edit (0 to cancel): ");
        if (id == 0) return;

        var a = course.Assignments.Find(x => x.Id == id);
        if (a == null) { Console.WriteLine("Assignment not found."); MenuHelper.Pause(); return; }

        MenuHelper.PrintHeader($"Edit: {a.Name}");
        string name = MenuHelper.ReadString($"Name [{a.Name}]: ");
        string desc = MenuHelper.ReadString($"Description [{a.Description}]: ");
        string pointsStr = MenuHelper.ReadString($"Points [{a.AvailablePoints}]: ");
        string dateStr = MenuHelper.ReadString($"Due date [{a.DueDate:MM/dd/yyyy}]: ");

        if (!string.IsNullOrWhiteSpace(name)) a.Name = name;
        if (!string.IsNullOrWhiteSpace(desc)) a.Description = desc;
        if (double.TryParse(pointsStr, out double pts)) a.AvailablePoints = pts;
        if (DateTime.TryParse(dateStr, out DateTime due)) a.DueDate = due;

        Console.WriteLine("Assignment updated.");
        MenuHelper.Pause();
    }

    private static void DeleteAssignment(Course course)
    {
        if (course.Assignments.Count == 0) { Console.WriteLine("No assignments."); return; }
        int id = MenuHelper.ReadInt("Enter assignment ID to delete (0 to cancel): ");
        if (id == 0) return;

        var a = course.Assignments.Find(x => x.Id == id);
        if (a == null) { Console.WriteLine("Assignment not found."); MenuHelper.Pause(); return; }

        Console.Write($"Delete '{a.Name}' and all its submissions? (y/n): ");
        if (Console.ReadLine()?.Trim().ToLower() != "y") return;

        course.Assignments.Remove(a);
        foreach (var g in course.AssignmentGroups)
            g.Assignments.RemoveAll(x => x.Id == id);

        Console.WriteLine("Assignment deleted.");
        MenuHelper.Pause();
    }

    // ── Modules ───────────────────────────────────────────────────────────────

    private static void ManageModules(Course course)
    {
        while (true)
        {
            MenuHelper.PrintHeader("Manage Modules");
            if (course.Modules.Count == 0)
                Console.WriteLine("  No modules.");
            else
                foreach (var m in course.Modules)
                    Console.WriteLine($"  [{m.Id}] {m.Name} ({m.Contents.Count} item(s))");

            Console.WriteLine("\n  1. Add module");
            Console.WriteLine("  2. Manage module content");
            Console.WriteLine("  3. Back");

            int choice = MenuHelper.ReadInt("\nSelect: ");
            switch (choice)
            {
                case 1: AddModule(course); break;
                case 2: SelectModuleForContent(course); break;
                case 3: return;
                default: Console.WriteLine("Invalid choice."); break;
            }
        }
    }

    private static void AddModule(Course course)
    {
        string name = MenuHelper.ReadString("Module name: ");
        var module = new Module(name);
        course.Modules.Add(module);
        Console.WriteLine($"Module '{name}' added with ID {module.Id}.");
        MenuHelper.Pause();
    }

    private static void SelectModuleForContent(Course course)
    {
        if (course.Modules.Count == 0) { Console.WriteLine("No modules."); return; }
        int id = MenuHelper.ReadInt("Enter module ID (0 to cancel): ");
        if (id == 0) return;

        var module = course.Modules.Find(m => m.Id == id);
        if (module == null) { Console.WriteLine("Module not found."); MenuHelper.Pause(); return; }

        ManageModuleContent(course, module);
    }

    private static void ManageModuleContent(Course course, Module module)
    {
        while (true)
        {
            MenuHelper.PrintHeader($"Module: {module.Name}");
            if (module.Contents.Count == 0)
                Console.WriteLine("  (no content)");
            else
                for (int i = 0; i < module.Contents.Count; i++)
                    Console.WriteLine($"  [{i + 1}] {module.Contents[i].Describe()}");

            Console.WriteLine("\n  1. Add page (text)");
            Console.WriteLine("  2. Add file");
            Console.WriteLine("  3. Add assignment");
            Console.WriteLine("  4. Modify content");
            Console.WriteLine("  5. Remove content");
            Console.WriteLine("  6. Back");

            int choice = MenuHelper.ReadInt("\nSelect: ");
            switch (choice)
            {
                case 1:
                    string text = MenuHelper.ReadString("Page content: ");
                    module.Contents.Add(new ModulePage(text));
                    Console.WriteLine("Page added.");
                    MenuHelper.Pause();
                    break;
                case 2:
                    string fileName = MenuHelper.ReadString("File name: ");
                    string filePath = MenuHelper.ReadString("File path: ");
                    module.Contents.Add(new ModuleFile(fileName, filePath));
                    Console.WriteLine("File added.");
                    MenuHelper.Pause();
                    break;
                case 3: AddAssignmentToModule(course, module); break;
                case 4: ModifyContent(module); break;
                case 5: RemoveContent(module); break;
                case 6: return;
                default: Console.WriteLine("Invalid choice."); break;
            }
        }
    }

    private static void AddAssignmentToModule(Course course, Module module)
    {
        if (course.Assignments.Count == 0) { Console.WriteLine("No assignments in course."); MenuHelper.Pause(); return; }

        foreach (var a in course.Assignments)
            Console.WriteLine($"  [{a.Id}] {a.Name}");

        int id = MenuHelper.ReadInt("Enter assignment ID (0 to cancel): ");
        if (id == 0) return;

        var assignment = course.Assignments.Find(a => a.Id == id);
        if (assignment == null) { Console.WriteLine("Assignment not found."); MenuHelper.Pause(); return; }

        module.Contents.Add(new ModuleAssignment(assignment));
        Console.WriteLine("Assignment added to module.");
        MenuHelper.Pause();
    }

    private static void ModifyContent(Module module)
    {
        if (module.Contents.Count == 0) { Console.WriteLine("No content to modify."); return; }
        int idx = MenuHelper.ReadInt("Enter content number to modify (0 to cancel): ");
        if (idx <= 0 || idx > module.Contents.Count) return;

        var content = module.Contents[idx - 1];
        if (content is ModulePage page)
        {
            string newText = MenuHelper.ReadString($"New content [{page.Content}]: ");
            if (!string.IsNullOrWhiteSpace(newText)) page.Content = newText;
            Console.WriteLine("Content updated.");
        }
        else if (content is ModuleFile file)
        {
            string newName = MenuHelper.ReadString($"File name [{file.FileName}]: ");
            string newPath = MenuHelper.ReadString($"File path [{file.FilePath}]: ");
            if (!string.IsNullOrWhiteSpace(newName)) file.FileName = newName;
            if (!string.IsNullOrWhiteSpace(newPath)) file.FilePath = newPath;
            Console.WriteLine("File updated.");
        }
        else
        {
            Console.WriteLine("This content type cannot be edited here.");
        }
        MenuHelper.Pause();
    }

    private static void RemoveContent(Module module)
    {
        if (module.Contents.Count == 0) { Console.WriteLine("No content to remove."); return; }
        int idx = MenuHelper.ReadInt("Enter content number to remove (0 to cancel): ");
        if (idx <= 0 || idx > module.Contents.Count) return;

        module.Contents.RemoveAt(idx - 1);
        Console.WriteLine("Content removed.");
        MenuHelper.Pause();
    }

    // ── Grading ───────────────────────────────────────────────────────────────

    private static void GradeSubmissions(Course course)
    {
        MenuHelper.PrintHeader("Grade Submissions");
        if (course.Assignments.Count == 0) { Console.WriteLine("No assignments."); MenuHelper.Pause(); return; }

        foreach (var a in course.Assignments)
            Console.WriteLine($"  [{a.Id}] {a.Name} ({a.Submissions.Count} submission(s))");

        int id = MenuHelper.ReadInt("\nEnter assignment ID (0 to cancel): ");
        if (id == 0) return;

        var assignment = course.Assignments.Find(a => a.Id == id);
        if (assignment == null) { Console.WriteLine("Assignment not found."); MenuHelper.Pause(); return; }

        var ungraded = assignment.Submissions.Where(s => !s.PointsEarned.HasValue).ToList();
        var graded = assignment.Submissions.Where(s => s.PointsEarned.HasValue).ToList();

        Console.WriteLine($"\n  {assignment.Name} — {assignment.AvailablePoints} pts available");
        Console.WriteLine($"  Ungraded: {ungraded.Count}  |  Graded: {graded.Count}");

        if (assignment.Submissions.Count == 0) { Console.WriteLine("No submissions."); MenuHelper.Pause(); return; }

        foreach (var sub in assignment.Submissions)
        {
            var student = AppData.Students.Find(s => s.Id == sub.StudentId);
            string studentName = student?.Name ?? $"Student #{sub.StudentId}";
            string gradeStr = sub.PointsEarned.HasValue ? $"{sub.PointsEarned:F1} pts" : "ungraded";
            Console.WriteLine($"\n  --- {studentName} [{gradeStr}] ---");
            Console.WriteLine($"  Submitted: {sub.SubmissionDate:MM/dd/yyyy HH:mm}");
            Console.WriteLine($"  Content: {sub.Content}");

            Console.Write("  Grade this submission? (y/n): ");
            if (Console.ReadLine()?.Trim().ToLower() != "y") continue;

            Console.WriteLine("  Grade by: 1) Points  2) Percentage");
            int mode = MenuHelper.ReadInt("  Select: ");

            if (mode == 1)
            {
                double pts = MenuHelper.ReadDouble($"  Points earned (out of {assignment.AvailablePoints}): ");
                sub.PointsEarned = Math.Min(pts, assignment.AvailablePoints);
            }
            else if (mode == 2)
            {
                double pct = MenuHelper.ReadDouble("  Percentage (0-100): ");
                sub.PointsEarned = assignment.AvailablePoints * pct / 100;
            }
            else { Console.WriteLine("  Invalid mode."); continue; }

            sub.GradeComment = MenuHelper.ReadString("  Comment (optional): ");
            Console.WriteLine($"  Graded: {sub.PointsEarned:F1} / {assignment.AvailablePoints} pts");
        }

        MenuHelper.Pause();
    }

    // ── Assignment Groups ─────────────────────────────────────────────────────

    private static void ManageAssignmentGroups(Course course)
    {
        while (true)
        {
            MenuHelper.PrintHeader("Assignment Groups");
            if (course.AssignmentGroups.Count == 0)
                Console.WriteLine("  No groups.");
            else
                foreach (var g in course.AssignmentGroups)
                    Console.WriteLine($"  [{g.Id}] {g.Name} — Weight: {g.Weight * 100:F0}% ({g.Assignments.Count} assignment(s))");

            Console.WriteLine("\n  1. Add group");
            Console.WriteLine("  2. Edit group");
            Console.WriteLine("  3. Delete group");
            Console.WriteLine("  4. Add assignment to group");
            Console.WriteLine("  5. Back");

            int choice = MenuHelper.ReadInt("\nSelect: ");
            switch (choice)
            {
                case 1: AddGroup(course); break;
                case 2: EditGroup(course); break;
                case 3: DeleteGroup(course); break;
                case 4: AddAssignmentToGroup(course); break;
                case 5: return;
                default: Console.WriteLine("Invalid choice."); break;
            }
        }
    }

    private static void AddGroup(Course course)
    {
        string name = MenuHelper.ReadString("Group name: ");
        double weight = MenuHelper.ReadDouble("Weight (e.g. 0.30 for 30%): ");
        var group = new AssignmentGroup(name, weight);
        course.AssignmentGroups.Add(group);
        Console.WriteLine($"Group '{name}' added.");
        MenuHelper.Pause();
    }

    private static void EditGroup(Course course)
    {
        if (course.AssignmentGroups.Count == 0) { Console.WriteLine("No groups."); return; }
        int id = MenuHelper.ReadInt("Enter group ID (0 to cancel): ");
        if (id == 0) return;

        var group = course.AssignmentGroups.Find(g => g.Id == id);
        if (group == null) { Console.WriteLine("Group not found."); MenuHelper.Pause(); return; }

        string name = MenuHelper.ReadString($"Name [{group.Name}]: ");
        string weightStr = MenuHelper.ReadString($"Weight [{group.Weight}]: ");

        if (!string.IsNullOrWhiteSpace(name)) group.Name = name;
        if (double.TryParse(weightStr, out double w)) group.Weight = w;

        Console.WriteLine("Group updated.");
        MenuHelper.Pause();
    }

    private static void DeleteGroup(Course course)
    {
        if (course.AssignmentGroups.Count == 0) { Console.WriteLine("No groups."); return; }
        int id = MenuHelper.ReadInt("Enter group ID to delete (0 to cancel): ");
        if (id == 0) return;

        var group = course.AssignmentGroups.Find(g => g.Id == id);
        if (group == null) { Console.WriteLine("Group not found."); MenuHelper.Pause(); return; }

        course.AssignmentGroups.Remove(group);
        Console.WriteLine("Group deleted.");
        MenuHelper.Pause();
    }

    private static void AddAssignmentToGroup(Course course)
    {
        if (course.AssignmentGroups.Count == 0) { Console.WriteLine("No groups."); return; }
        if (course.Assignments.Count == 0) { Console.WriteLine("No assignments."); return; }

        Console.WriteLine("  Groups:");
        foreach (var g in course.AssignmentGroups)
            Console.WriteLine($"    [{g.Id}] {g.Name}");
        int gid = MenuHelper.ReadInt("Enter group ID (0 to cancel): ");
        if (gid == 0) return;

        var group = course.AssignmentGroups.Find(g => g.Id == gid);
        if (group == null) { Console.WriteLine("Group not found."); MenuHelper.Pause(); return; }

        Console.WriteLine("  Assignments:");
        foreach (var a in course.Assignments)
        {
            bool inGroup = group.Assignments.Any(x => x.Id == a.Id);
            Console.WriteLine($"    [{a.Id}] {a.Name}{(inGroup ? " [in group]" : "")}");
        }

        int aid = MenuHelper.ReadInt("Enter assignment ID (0 to cancel): ");
        if (aid == 0) return;

        var assignment = course.Assignments.Find(a => a.Id == aid);
        if (assignment == null) { Console.WriteLine("Assignment not found."); MenuHelper.Pause(); return; }

        if (group.Assignments.Any(a => a.Id == aid)) { Console.WriteLine("Already in group."); MenuHelper.Pause(); return; }

        group.Assignments.Add(assignment);
        Console.WriteLine($"'{assignment.Name}' added to group '{group.Name}'.");
        MenuHelper.Pause();
    }

    // ── Copy / Delete Course ──────────────────────────────────────────────────

    private static void CopyCourse(Instructor instructor, Course course)
    {
        MenuHelper.PrintHeader("Copy Course");
        Console.WriteLine($"  This will create a deep copy of '{course.Name}' without the roster or submissions.");
        Console.Write("  Continue? (y/n): ");
        if (Console.ReadLine()?.Trim().ToLower() != "y") return;

        var copy = course.DeepCopy(instructor);
        AppData.Courses.Add(copy);
        Console.WriteLine($"Course copied as '{copy.Name}' (ID {copy.Id}).");
        MenuHelper.Pause();
    }

    private static bool DeleteCourse(Course course)
    {
        MenuHelper.PrintHeader("Delete Course");
        Console.WriteLine($"  Delete '{course.Name}'? Students remain in the system.");
        Console.Write("  Confirm (y/n): ");
        if (Console.ReadLine()?.Trim().ToLower() != "y") return false;

        AppData.Courses.Remove(course);
        Console.WriteLine("Course deleted.");
        MenuHelper.Pause();
        return true;
    }
}
