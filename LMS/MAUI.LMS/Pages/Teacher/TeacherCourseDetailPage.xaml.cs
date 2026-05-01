using LMS.Core;
using LMS.Core.Models;

namespace MAUI.LMS.Pages.Teacher;

[QueryProperty(nameof(InstructorId), "instructorId")]
[QueryProperty(nameof(CourseId), "courseId")]
public partial class TeacherCourseDetailPage : ContentPage
{
    private Instructor? _instructor;
    private Course? _course;

    public string InstructorId
    {
        set { if (int.TryParse(value, out int id)) _instructor = AppData.Instructors.Find(i => i.Id == id); }
    }

    public string CourseId
    {
        set { if (int.TryParse(value, out int id)) _course = AppData.Courses.Find(c => c.Id == id); }
    }

    public TeacherCourseDetailPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (_course == null) return;

        Title = _course.Code;
        CourseNameLabel.Text = $"{_course.Code} — {_course.Name}";
        CourseInfoLabel.Text = $"{_course.Semester}  ·  Section {_course.Section}  ·  {_course.Roster.Count} student(s)";
        CourseDescLabel.Text = _course.Description;
    }

    private async void OnRosterClicked(object? sender, EventArgs e) =>
        await GoTo("teacher/course/roster");

    private async void OnAssignmentsClicked(object? sender, EventArgs e) =>
        await GoTo("teacher/course/assignments");

    private async void OnModulesClicked(object? sender, EventArgs e) =>
        await GoTo("teacher/course/modules");

    private async void OnGradeSubmissionsClicked(object? sender, EventArgs e) =>
        await GoTo("teacher/course/grade-submissions");

    private async void OnAnnouncementsClicked(object? sender, EventArgs e) =>
        await GoTo("teacher/course/announcements");

    private async void OnCopyAssignmentsClicked(object? sender, EventArgs e) =>
        await GoTo("teacher/course/copy-assignments");

    private async void OnRosterTransferClicked(object? sender, EventArgs e) =>
        await GoTo("teacher/course/roster-transfer");

    private async void OnAssignmentTransferClicked(object? sender, EventArgs e) =>
        await GoTo("teacher/course/assignment-transfer");

    private async void OnExportGradebookClicked(object? sender, EventArgs e) =>
        await GoTo("teacher/course/gradebook");

    private async void OnCourseSettingsClicked(object? sender, EventArgs e) =>
        await GoTo("teacher/course/settings");

    private async Task GoTo(string route)
    {
        if (_instructor == null || _course == null) return;
        await Shell.Current.GoToAsync($"{route}?instructorId={_instructor.Id}&courseId={_course.Id}");
    }

    private async void OnDeleteCourseClicked(object? sender, EventArgs e)
    {
        if (_course == null) return;
        bool confirmed = await DisplayAlertAsync("Delete Course",
            $"Delete '{_course.Name}'? Students remain in the system.", "Delete", "Cancel");
        if (!confirmed) return;

        AppData.Courses.Remove(_course);
        await Shell.Current.GoToAsync("..");
    }
}
