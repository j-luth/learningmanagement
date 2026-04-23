using LMS.Core;
using LMS.Core.Models;

namespace MAUI.LMS.Pages.Teacher;

public partial class ManageStudentsPage : ContentPage
{
    public ManageStudentsPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        Refresh();
    }

    private void Refresh()
    {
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

        AppData.Students.Add(new Student(name, code, classification));
        Refresh();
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

        Refresh();
    }

    private async void OnDeleteStudentClicked(object? sender, EventArgs e)
    {
        if (sender is not Button btn || btn.CommandParameter is not int id) return;
        var student = AppData.Students.Find(s => s.Id == id);
        if (student == null) return;

        bool confirmed = await DisplayAlert("Delete Student",
            $"Remove {student.Name} from the system? This will unenroll them from all courses and delete all their submissions.",
            "Delete", "Cancel");
        if (!confirmed) return;

        // Remove from all course rosters and delete submissions — ISSUE-40
        foreach (var course in AppData.Courses)
        {
            course.Roster.RemoveAll(s => s.Id == id);
            foreach (var assignment in course.Assignments)
                assignment.Submissions.RemoveAll(s => s.StudentId == id);
        }

        AppData.Students.RemoveAll(s => s.Id == id);
        Refresh();
    }

    private class StudentItem(Student s)
    {
        public int StudentId { get; } = s.Id;
        public string Name { get; } = s.Name;
        public string Info { get; } = $"{s.Code}  ·  {s.Classification}";
    }
}
