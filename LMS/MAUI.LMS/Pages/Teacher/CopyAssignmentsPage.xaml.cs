using LMS.Core;
using LMS.Core.Models;

namespace MAUI.LMS.Pages.Teacher;

[QueryProperty(nameof(InstructorId), "instructorId")]
[QueryProperty(nameof(CourseId), "courseId")]
public partial class CopyAssignmentsPage : ContentPage
{
    private Course? _course;
    private List<Course> _otherCourses = [];
    private Course? _sourceCourse;

    public string InstructorId { set { } }
    public string CourseId
    {
        set { if (int.TryParse(value, out int id)) _course = AppData.Courses.Find(c => c.Id == id); }
    }

    public CopyAssignmentsPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (_course == null) return;

        _otherCourses = AppData.Courses.Where(c => c.Id != _course.Id).ToList();
        SourceCoursePicker.ItemsSource = _otherCourses.Select(c => $"{c.Code} — {c.Name} ({c.Semester})").ToList();
        AssignmentsCollection.ItemsSource = null;
    }

    private void OnSourceCourseSelected(object? sender, EventArgs e)
    {
        if (SourceCoursePicker.SelectedIndex < 0) return;
        _sourceCourse = _otherCourses[SourceCoursePicker.SelectedIndex];
        AssignmentsCollection.ItemsSource = _sourceCourse.Assignments
            .Select(a => new
            {
                AssignmentId = a.Id,
                DisplayName = a is Quiz ? $"[Quiz] {a.Name}" : a.Name,
                Info = $"Due: {a.DueDate:MM/dd/yyyy}  ·  {a.AvailablePoints} pts"
            })
            .ToList();
    }

    private async void OnCopyClicked(object? sender, EventArgs e)
    {
        if (sender is not Button btn || _course == null || _sourceCourse == null) return;
        int id = (int)btn.CommandParameter;
        var assignment = _sourceCourse.Assignments.Find(a => a.Id == id);
        if (assignment == null) return;

        // Deep copy without submissions — ISSUE-43
        var copy = assignment.DeepCopy();
        _course.Assignments.Add(copy);
        await DisplayAlertAsync("Copied", $"'{assignment.Name}' has been copied into this course.", "OK");
    }
}
