using LMS.Core;
using LMS.Core.Models;

namespace MAUI.LMS.Pages.Students;

[QueryProperty(nameof(StudentId), "studentId")]
public partial class StudentCoursesPage : ContentPage
{
    private Student? _student;

    public string StudentId
    {
        set
        {
            if (int.TryParse(value, out int id))
                _student = AppData.Students.Find(s => s.Id == id);
        }
    }

    public StudentCoursesPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (_student == null) return;

        WelcomeLabel.Text = $"Welcome, {_student.Name}!";
        Title = $"{_student.Name}'s Courses";

        var enrolled = AppData.Courses
            .Where(c => c.Roster.Any(s => s.Id == _student.Id))
            .ToList();

        EmptyLabel.IsVisible = enrolled.Count == 0;
        CoursesCollection.IsVisible = enrolled.Count > 0;

        CoursesCollection.ItemsSource = enrolled
            .Select(c => new CourseItem(c, _student.Id))
            .ToList();
    }

    private async void OnCourseSelected(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not CourseItem item || _student == null) return;
        CoursesCollection.SelectedItem = null;
        await Shell.Current.GoToAsync($"student/course?studentId={_student.Id}&courseId={item.CourseId}");
    }

    private async void OnBackClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//main");
    }

    // Lightweight display model for the collection view
    private class CourseItem
    {
        public int CourseId { get; }
        public string DisplayName { get; }
        public string Semester { get; }
        public string SectionInfo { get; }
        public string LetterGrade { get; }
        public Color GradeColor { get; }

        public CourseItem(Course course, int studentId)
        {
            CourseId = course.Id;
            DisplayName = $"{course.Code} — {course.Name}";
            Semester = course.Semester;
            SectionInfo = $"Section {course.Section}";

            double pct = course.CalculateCourseGrade(studentId);
            LetterGrade = course.GetLetterGrade(studentId);
            GradeColor = LetterGrade switch
            {
                "A" => Colors.Green,
                "B" => Colors.Blue,
                "C" => Colors.DarkGoldenrod,
                "D" => Colors.OrangeRed,
                _ => Colors.Red
            };
        }
    }
}
