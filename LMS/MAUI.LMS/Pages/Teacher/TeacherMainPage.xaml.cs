using LMS.Core;
using LMS.Core.Models;

namespace MAUI.LMS.Pages.Teacher;

[QueryProperty(nameof(InstructorId), "instructorId")]
public partial class TeacherMainPage : ContentPage
{
    private Instructor? _instructor;

    public string InstructorId
    {
        set { if (int.TryParse(value, out int id)) _instructor = AppData.Instructors.Find(i => i.Id == id); }
    }

    public TeacherMainPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (_instructor == null) return;

        Title = $"{_instructor.Name}";
        InstructorLabel.Text = _instructor.Name;

        var courses = AppData.Courses
            .Where(c => c.Instructor.Id == _instructor.Id)
            .OrderBy(c => c.Semester).ThenBy(c => c.Code)
            .ToList();

        CoursesCollection.ItemsSource = courses
            .Select(c => new CourseItem(c))
            .ToList();
    }

    private async void OnAddCourseClicked(object? sender, EventArgs e)
    {
        if (_instructor == null) return;

        string code = await DisplayPromptAsync("New Course", "Course code (e.g. COP3330):");
        if (string.IsNullOrWhiteSpace(code)) return;
        string name = await DisplayPromptAsync("New Course", "Course name:");
        if (string.IsNullOrWhiteSpace(name)) return;
        string desc = await DisplayPromptAsync("New Course", "Description:");
        if (desc == null) return;
        string semester = await DisplayPromptAsync("New Course", "Semester (e.g. Fall 2025):");
        if (string.IsNullOrWhiteSpace(semester)) return;
        string section = await DisplayPromptAsync("New Course", "Section (e.g. 001):");
        if (string.IsNullOrWhiteSpace(section)) return;

        var course = new Course(code, name, desc ?? "", semester, section, _instructor);
        AppData.Courses.Add(course);
        OnAppearing();
    }

    private async void OnManageStudentsClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("teacher/students");
    }

    // ISSUE-54
    private async void OnManageSemestersClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("teacher/semesters");
    }

    private async void OnCourseSelected(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not CourseItem item || _instructor == null) return;
        CoursesCollection.SelectedItem = null;
        await Shell.Current.GoToAsync($"teacher/course?instructorId={_instructor.Id}&courseId={item.CourseId}");
    }

    private async void OnBackClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//main");
    }

    private class CourseItem(Course c)
    {
        public int CourseId { get; } = c.Id;
        public string DisplayName { get; } = $"{c.Code} — {c.Name}";
        public string Semester { get; } = c.Semester;
        public string Info { get; } = $"Section {c.Section}  ·  {c.Roster.Count} student(s)";
    }
}
