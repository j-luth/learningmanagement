using LMS.Core;
using LMS.Core.Models;

namespace MAUI.LMS.Pages.Students;

[QueryProperty(nameof(StudentId), "studentId")]
[QueryProperty(nameof(CourseId), "courseId")]
public partial class StudentCourseDetailPage : ContentPage
{
    private Student? _student;
    private Course? _course;

    public string StudentId
    {
        set { if (int.TryParse(value, out int id)) _student = AppData.Students.Find(s => s.Id == id); }
    }

    public string CourseId
    {
        set { if (int.TryParse(value, out int id)) _course = AppData.Courses.Find(c => c.Id == id); }
    }

    public StudentCourseDetailPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (_student == null || _course == null) return;

        Title = _course.Code;
        CourseNameLabel.Text = $"{_course.Code} — {_course.Name}";
        CourseInfoLabel.Text = $"{_course.Semester}  ·  Section {_course.Section}  ·  Instructor: {_course.Instructor.Name}";
        CourseDescLabel.Text = _course.Description;

        // Letter grade display — ISSUE-38, custom color — ISSUE-59
        string letter = _course.GetLetterGrade(_student.Id);
        double pct = _course.CalculateCourseGrade(_student.Id);
        LetterGradeLabel.Text = letter;
        PercentLabel.Text = $"{pct:F1}%";
        LetterGradeLabel.TextColor = ResolveGradeColor(_course, letter);

        // Announcements — ISSUE-45

        bool hasAnnouncements = _course.Announcements.Count > 0;
        AnnouncementsCollection.IsVisible = hasAnnouncements;
        NoAnnouncementsLabel.IsVisible = !hasAnnouncements;
        AnnouncementsCollection.ItemsSource = _course.Announcements
            .OrderByDescending(a => a.PostedDate).ToList();
    }

    // Returns the custom hex color if the teacher set one, otherwise falls back to defaults — ISSUE-59
    private static Color ResolveGradeColor(Course course, string letter)
    {
        var range = course.GradeRanges.Find(r => r.Letter == letter);
        if (!string.IsNullOrEmpty(range?.HexColor))
        {
            try { return Color.FromArgb(range.HexColor); }
            catch { }
        }
        return letter switch
        {
            "A" => Colors.Green,
            "B" => Colors.Blue,
            "C" => Colors.DarkGoldenrod,
            "D" => Colors.OrangeRed,
            _ => Colors.Red
        };
    }

    private async void OnViewModulesClicked(object? sender, EventArgs e)
    {
        if (_student == null || _course == null) return;
        await Shell.Current.GoToAsync($"student/course/modules?studentId={_student.Id}&courseId={_course.Id}");
    }

    private async void OnViewAssignmentsClicked(object? sender, EventArgs e)
    {
        if (_student == null || _course == null) return;
        await Shell.Current.GoToAsync($"student/course/grades?studentId={_student.Id}&courseId={_course.Id}&viewOnly=true");
    }

    private async void OnSubmitClicked(object? sender, EventArgs e)
    {
        if (_student == null || _course == null) return;
        await Shell.Current.GoToAsync($"student/course/submit?studentId={_student.Id}&courseId={_course.Id}");
    }

    private async void OnViewGradesClicked(object? sender, EventArgs e)
    {
        if (_student == null || _course == null) return;
        await Shell.Current.GoToAsync($"student/course/grades?studentId={_student.Id}&courseId={_course.Id}&viewOnly=false");
    }
}
