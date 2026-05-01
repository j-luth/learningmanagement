using LMS.Core;
using LMS.Core.Models;
using MAUI.LMS.Services;

namespace MAUI.LMS.Pages.Teacher;

// Student CRUD now goes through the API — ISSUE-51
public partial class ManageStudentsPage : ContentPage
{
    public ManageStudentsPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await Refresh();
    }

    private async Task Refresh()
    {
        // Pull students from the API so we stay in sync — ISSUE-51
        // If the API isn't running we fall back to whatever is in AppData already
        await LmsApiService.SyncStudentsToAppDataAsync();

        StudentsCollection.ItemsSource = AppData.Students
            .Select(s => new StudentItem(s))
            .ToList();
    }

    private async void OnAddStudentClicked(object? sender, EventArgs e)
    {
        string name = await DisplayPromptAsync("Add Student", "Full name:");
        if (string.IsNullOrWhiteSpace(name)) return;
        string code = await DisplayPromptAsync("Add Student", "Student ID (code):");
        if (string.IsNullOrWhiteSpace(code)) return;
        string classification = await DisplayPromptAsync("Add Student", "Classification (Freshman/Sophomore/Junior/Senior):", initialValue: "Freshman");
        if (string.IsNullOrWhiteSpace(classification)) return;
        // email is optional — ISSUE-58
        string email = await DisplayPromptAsync("Add Student", "Email address (optional):", keyboard: Keyboard.Email) ?? "";

        // Try to create via API first, then fall back to local
        var created = await LmsApiService.CreateStudentAsync(name, code, classification);
        if (created != null)
        {
            created.Email = email;
            AppData.Students.Add(created);
        }
        else
        {
            AppData.Students.Add(new Student(name, code, classification) { Email = email });
        }

        await Refresh();
    }

    private async void OnEditStudentClicked(object? sender, EventArgs e)
    {
        if (sender is not Button btn || btn.CommandParameter is not int id) return;
        var student = AppData.Students.Find(s => s.Id == id);
        if (student == null) return;

        string name = await DisplayPromptAsync("Edit Student", "Full name:", initialValue: student.Name);
        if (!string.IsNullOrWhiteSpace(name)) student.Name = name;

        string code = await DisplayPromptAsync("Edit Student", "Student ID (code):", initialValue: student.Code);
        if (!string.IsNullOrWhiteSpace(code)) student.Code = code;

        string classification = await DisplayPromptAsync("Edit Student", "Classification:", initialValue: student.Classification);
        if (!string.IsNullOrWhiteSpace(classification)) student.Classification = classification;

        // email — ISSUE-58
        string email = await DisplayPromptAsync("Edit Student", "Email address:", initialValue: student.Email, keyboard: Keyboard.Email) ?? student.Email;
        student.Email = email;

        // Push the update to the API
        await LmsApiService.UpdateStudentAsync(id, student.Name, student.Code, student.Classification);

        await Refresh();
    }

    private async void OnDeleteStudentClicked(object? sender, EventArgs e)
    {
        if (sender is not Button btn || btn.CommandParameter is not int id) return;
        var student = AppData.Students.Find(s => s.Id == id);
        if (student == null) return;

        bool confirmed = await DisplayAlertAsync("Delete Student",
            $"Remove {student.Name} from the system? This will unenroll them from all courses and delete all their submissions.",
            "Delete", "Cancel");
        if (!confirmed) return;

        // Delete on the API side (it handles cascading cleanup)
        bool deleted = await LmsApiService.DeleteStudentAsync(id);

        // Also clean up locally regardless of API result
        foreach (var course in AppData.Courses)
        {
            course.Roster.RemoveAll(s => s.Id == id);
            foreach (var assignment in course.Assignments)
                assignment.Submissions.RemoveAll(s => s.StudentId == id);
        }
        AppData.Students.RemoveAll(s => s.Id == id);

        await Refresh();
    }

    private class StudentItem(Student s)
    {
        public int StudentId { get; } = s.Id;
        public string Name { get; } = s.Name;
        public string Info { get; } = $"{s.Code}  ·  {s.Classification}";
    }
}
