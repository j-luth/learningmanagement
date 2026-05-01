using LMS.Core;
using LMS.Core.Models;

namespace MAUI.LMS.Pages.Teacher;

[QueryProperty(nameof(InstructorId), "instructorId")]
[QueryProperty(nameof(CourseId), "courseId")]
public partial class ExportGradebookPage : ContentPage
{
    private Course? _course;

    public string InstructorId { set { } }
    public string CourseId
    {
        set { if (int.TryParse(value, out int id)) _course = AppData.Courses.Find(c => c.Id == id); }
    }

    public ExportGradebookPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (_course == null) return;
        PreviewLabel.Text = BuildCsv(_course, previewOnly: true);
    }

    private async void OnExportClicked(object? sender, EventArgs e)
    {
        if (_course == null) return;

        string content = BuildCsv(_course, previewOnly: false);
        string path = Path.Combine(FileSystem.AppDataDirectory, $"{_course.Code}_gradebook.csv");
        await File.WriteAllTextAsync(path, content);

        StatusLabel.Text = $"Gradebook saved to: {path}";
        StatusLabel.IsVisible = true;
        await DisplayAlertAsync("Export Complete", $"Gradebook saved to:\n{path}", "OK");
    }

    // ISSUE-48: one column per assignment, one row per student
    private static string BuildCsv(Course course, bool previewOnly)
    {
        var sb = new System.Text.StringBuilder();

        // Header: Student,Code,[assignment names...],Overall%,LetterGrade
        var header = new List<string> { "Student", "Code" };
        header.AddRange(course.Assignments.Select(a => EscapeCsv(a.Name)));
        header.Add("Overall%");
        header.Add("LetterGrade");
        sb.AppendLine(string.Join(",", header));

        int rowLimit = previewOnly ? Math.Min(course.Roster.Count, 5) : course.Roster.Count;

        for (int i = 0; i < rowLimit; i++)
        {
            var student = course.Roster[i];
            var row = new List<string> { EscapeCsv(student.Name), EscapeCsv(student.Code) };

            foreach (var a in course.Assignments)
            {
                var sub = a.Submissions.Find(s => s.StudentId == student.Id);
                if (sub?.PointsEarned.HasValue == true)
                    row.Add($"{sub.PointsEarned:F1}/{a.AvailablePoints}");
                else
                    row.Add(sub == null ? "NS" : "NG");   // NS=not submitted, NG=not graded
            }

            double overall = course.CalculateCourseGrade(student.Id);
            row.Add($"{overall:F1}");
            row.Add(course.GetLetterGrade(student.Id));
            sb.AppendLine(string.Join(",", row));
        }

        if (previewOnly && course.Roster.Count > 5)
            sb.AppendLine($"... ({course.Roster.Count - 5} more students)");

        return sb.ToString();
    }

    private static string EscapeCsv(string v) =>
        v.Contains(',') || v.Contains('"') ? $"\"{v.Replace("\"", "\"\"")}\"" : v;
}
