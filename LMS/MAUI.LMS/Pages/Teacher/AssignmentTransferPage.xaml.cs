using LMS.Core;
using LMS.Core.Models;

namespace MAUI.LMS.Pages.Teacher;

[QueryProperty(nameof(InstructorId), "instructorId")]
[QueryProperty(nameof(CourseId), "courseId")]
public partial class AssignmentTransferPage : ContentPage
{
    private Course? _course;

    public string InstructorId { set { } }
    public string CourseId
    {
        set { if (int.TryParse(value, out int id)) _course = AppData.Courses.Find(c => c.Id == id); }
    }

    public AssignmentTransferPage()
    {
        InitializeComponent();
    }

    // ISSUE-46: export assignments
    private async void OnExportClicked(object? sender, EventArgs e)
    {
        if (_course == null) return;

        // CSV columns: Type,Name,Description,AvailablePoints,DueDate,Question
        var lines = new List<string> { "Type,Name,Description,AvailablePoints,DueDate,Question" };
        foreach (var a in _course.Assignments)
        {
            string type = a is Quiz ? "Quiz" : "Assignment";
            string question = a is Quiz q ? EscapeCsv(q.Question) : "";
            lines.Add($"{type},{EscapeCsv(a.Name)},{EscapeCsv(a.Description)},{a.AvailablePoints},{a.DueDate:MM/dd/yyyy},{question}");
        }

        string content = string.Join(Environment.NewLine, lines);
        string path = Path.Combine(FileSystem.AppDataDirectory, $"{_course.Code}_assignments.csv");
        await File.WriteAllTextAsync(path, content);

        StatusLabel.Text = $"Exported to: {path}";
        StatusLabel.IsVisible = true;
        await DisplayAlertAsync("Export Complete", $"Assignments saved to:\n{path}", "OK");
    }

    // ISSUE-46: import assignments (idempotent by name)
    private async void OnImportClicked(object? sender, EventArgs e)
    {
        if (_course == null) return;
        try
        {
            var result = await FilePicker.Default.PickAsync(new PickOptions
            {
                PickerTitle = "Select Assignment CSV",
                FileTypes = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
                {
                    { DevicePlatform.iOS, ["public.comma-separated-values-text"] },
                    { DevicePlatform.MacCatalyst, ["csv"] },
                    { DevicePlatform.Android, ["text/csv"] },
                    { DevicePlatform.WinUI, [".csv"] }
                })
            });
            if (result == null) return;

            string[] lines = await File.ReadAllLinesAsync(result.FullPath);
            int added = 0, skipped = 0;

            foreach (var line in lines.Skip(1))
            {
                var parts = SplitCsvLine(line);
                if (parts.Length < 5) continue;

                string type = parts[0].Trim();
                string name = parts[1].Trim();
                string desc = parts[2].Trim();
                if (!double.TryParse(parts[3].Trim(), out double pts)) pts = 100;
                if (!DateTime.TryParse(parts[4].Trim(), out DateTime due)) due = DateTime.Now.AddDays(7);
                string question = parts.Length > 5 ? parts[5].Trim() : "";

                if (_course.Assignments.Any(a => a.Name == name)) { skipped++; continue; }

                if (type.Equals("Quiz", StringComparison.OrdinalIgnoreCase))
                    _course.Assignments.Add(new Quiz(name, desc, pts, due, question));
                else
                    _course.Assignments.Add(new Assignment(name, desc, pts, due));
                added++;
            }

            string msg = $"Import complete: {added} added, {skipped} skipped (duplicate names).";
            StatusLabel.Text = msg;
            StatusLabel.IsVisible = true;
            await DisplayAlertAsync("Import Complete", msg, "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Import Failed", ex.Message, "OK");
        }
    }

    private static string EscapeCsv(string value) =>
        value.Contains(',') || value.Contains('"') ? $"\"{value.Replace("\"", "\"\"")}\"" : value;

    private static string[] SplitCsvLine(string line)
    {
        var result = new List<string>();
        bool inQuotes = false;
        var current = new System.Text.StringBuilder();
        foreach (char c in line)
        {
            if (c == '"') inQuotes = !inQuotes;
            else if (c == ',' && !inQuotes) { result.Add(current.ToString()); current.Clear(); }
            else current.Append(c);
        }
        result.Add(current.ToString());
        return [.. result];
    }
}
