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
        // Clear the search bar so it doesn't carry over from a previous visit
        StudentSearchBar.Text = string.Empty;
        Refresh();
    }

    private void Refresh(string filter = "")
    {
        if (_course == null) return;
        RosterCountLabel.Text = $"{_course.Roster.Count} student(s) enrolled";

        // Filter the roster by name or code if a search term is present — ISSUE-53
        var displayed = string.IsNullOrWhiteSpace(filter)
            ? _course.Roster
            : _course.Roster.Where(s =>
                s.Name.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                s.Code.Contains(filter, StringComparison.OrdinalIgnoreCase)).ToList();

        RosterCollection.ItemsSource = displayed
            .Select(s => new { StudentId = s.Id, s.Name, Info = $"{s.Code}  ·  {s.Classification}" })
            .ToList();
    }

    // Re-filter as the user types in the search bar — ISSUE-53
    private void OnSearchTextChanged(object? sender, TextChangedEventArgs e)
    {
        Refresh(e.NewTextValue ?? string.Empty);
    }

    private async void OnEnrollStudentClicked(object? sender, EventArgs e)
    {
        if (_course == null) return;

        var available = AppData.Students
            .Where(s => !_course.Roster.Any(r => r.Id == s.Id))
            .ToList();

        if (available.Count == 0)
        {
            await DisplayAlertAsync("Enroll", "All students are already enrolled, or no students exist in the system.", "OK");
            return;
        }

        string[] names = available.Select(s => $"{s.Name} ({s.Code})").ToArray();
        string? choice = await DisplayActionSheetAsync("Select student to enroll:", "Cancel", null, names);
        if (choice == null || choice == "Cancel") return;

        int idx = Array.IndexOf(names, choice);
        _course.Roster.Add(available[idx]);
        Refresh(StudentSearchBar.Text ?? string.Empty);
    }

    private async void OnRemoveStudentClicked(object? sender, EventArgs e)
    {
        if (sender is not Button btn || _course == null) return;
        int id = (int)btn.CommandParameter;
        var student = _course.Roster.Find(s => s.Id == id);
        if (student == null) return;

        bool confirmed = await DisplayAlertAsync("Remove Student", $"Remove {student.Name} from this course?", "Remove", "Cancel");
        if (!confirmed) return;

        _course.Roster.RemoveAll(s => s.Id == id);
        Refresh(StudentSearchBar.Text ?? string.Empty);
    }
}
