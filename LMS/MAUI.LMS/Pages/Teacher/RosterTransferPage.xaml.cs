using LMS.Core;
using LMS.Core.Models;

namespace MAUI.LMS.Pages.Teacher;

[QueryProperty(nameof(InstructorId), "instructorId")]
[QueryProperty(nameof(CourseId), "courseId")]
public partial class RosterTransferPage : ContentPage
{
    private Course? _course;

    public string InstructorId { set { } }
    public string CourseId
    {
        set { if (int.TryParse(value, out int id)) _course = AppData.Courses.Find(c => c.Id == id); }
    }

    public RosterTransferPage()
    {
        InitializeComponent();
    }

    private async void OnExportClicked(object? sender, EventArgs e)
    {
        if (_course == null) return;

        var lines = new List<string> { "Name,Code,Classification" };
        lines.AddRange(_course.Roster.Select(s => $"{EscapeCsv(s.Name)},{EscapeCsv(s.Code)},{EscapeCsv(s.Classification)}"));

        string content = string.Join(Environment.NewLine, lines);
        string path = Path.Combine(FileSystem.AppDataDirectory, $"{_course.Code}_roster.csv");
        await File.WriteAllTextAsync(path, content);

        ShowStatus($"Roster exported to: {path}");
        await DisplayAlertAsync("Export Complete", $"Roster saved to:\n{path}", "OK");
    }

    private async void OnImportClicked(object? sender, EventArgs e)
    {
        if (_course == null) return;
        try
        {
            var result = await FilePicker.Default.PickAsync(new PickOptions
            {
                PickerTitle = "Select Roster CSV",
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

            // Skip header row — ISSUE-44 idempotent import
            foreach (var line in lines.Skip(1))
            {
                var parts = line.Split(',');
                if (parts.Length < 3) continue;

                string name = parts[0].Trim().Trim('"');
                string code = parts[1].Trim().Trim('"');
                string classification = parts[2].Trim().Trim('"');

                // Find existing student by code
                var existing = AppData.Students.Find(s => s.Code == code);
                if (existing == null)
                {
                    existing = new Student(name, code, classification);
                    AppData.Students.Add(existing);
                }

                // Only enroll if not already in roster — non-destructive
                if (!_course.Roster.Any(r => r.Id == existing.Id))
                {
                    _course.Roster.Add(existing);
                    added++;
                }
                else
                {
                    skipped++;
                }
            }

            string msg = $"Import complete: {added} student(s) added, {skipped} already enrolled.";
            ShowStatus(msg);
            await DisplayAlertAsync("Import Complete", msg, "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Import Failed", ex.Message, "OK");
        }
    }

    private void ShowStatus(string msg)
    {
        StatusLabel.Text = msg;
        StatusLabel.IsVisible = true;
    }

    private static string EscapeCsv(string value) =>
        value.Contains(',') ? $"\"{value}\"" : value;
}
