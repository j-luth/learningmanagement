using LMS.Core;
using LMS.Core.Models;

namespace MAUI.LMS.Pages.Teacher;

[QueryProperty(nameof(InstructorId), "instructorId")]
[QueryProperty(nameof(CourseId), "courseId")]
public partial class ManageRosterPage : ContentPage
{
    private Course? _course;

    public string InstructorId { set { } }
    public string CourseId
    {
        set { if (int.TryParse(value, out int id)) _course = AppData.Courses.Find(c => c.Id == id); }
    }

    public ManageRosterPage()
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
        if (_course == null) return;
        RosterCountLabel.Text = $"{_course.Roster.Count} student(s) enrolled";
        RosterCollection.ItemsSource = _course.Roster
            .Select(s => new { StudentId = s.Id, s.Name, Info = $"{s.Code}  ·  {s.Classification}" })
            .ToList();
    }

    private async void OnEnrollStudentClicked(object? sender, EventArgs e)
    {
        if (_course == null) return;

        var available = AppData.Students
            .Where(s => !_course.Roster.Any(r => r.Id == s.Id))
            .ToList();

        if (available.Count == 0)
        {
            await DisplayAlert("Enroll", "All students are already enrolled, or no students exist in the system.", "OK");
            return;
        }

        string[] names = available.Select(s => $"{s.Name} ({s.Code})").ToArray();
        string? choice = await DisplayActionSheet("Select student to enroll:", "Cancel", null, names);
        if (choice == null || choice == "Cancel") return;

        int idx = Array.IndexOf(names, choice);
        _course.Roster.Add(available[idx]);
        Refresh();
    }

    private async void OnRemoveStudentClicked(object? sender, EventArgs e)
    {
        if (sender is not Button btn || _course == null) return;
        int id = (int)btn.CommandParameter;
        var student = _course.Roster.Find(s => s.Id == id);
        if (student == null) return;

        bool confirmed = await DisplayAlert("Remove Student", $"Remove {student.Name} from this course?", "Remove", "Cancel");
        if (!confirmed) return;

        _course.Roster.RemoveAll(s => s.Id == id);
        Refresh();
    }
}
