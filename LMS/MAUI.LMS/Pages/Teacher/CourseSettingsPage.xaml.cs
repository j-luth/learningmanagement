using LMS.Core;
using LMS.Core.Models;

namespace MAUI.LMS.Pages.Teacher;

[QueryProperty(nameof(InstructorId), "instructorId")]
[QueryProperty(nameof(CourseId), "courseId")]
public partial class CourseSettingsPage : ContentPage
{
    private Course? _course;

    public string InstructorId { set { } }
    public string CourseId
    {
        set { if (int.TryParse(value, out int id)) _course = AppData.Courses.Find(c => c.Id == id); }
    }

    public CourseSettingsPage()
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
        var sorted = _course.GradeRanges.OrderByDescending(r => r.MinPercent).ToList();
        GradeRangesCollection.ItemsSource = sorted.Select((r, i) =>
        {
            double max = i == 0 ? 100 : sorted[i - 1].MinPercent;
            string rangeText = r.MinPercent == 0 && i == sorted.Count - 1
                ? $"Below {max:F0}%"
                : $"{r.MinPercent:F0}% – {max:F0}%";

            // Use the custom hex color if set, otherwise fall back to defaults — ISSUE-59
            Color gradeColor = ResolveColor(r);

            string colorHint = !string.IsNullOrEmpty(r.HexColor) ? $"  ({r.HexColor})" : "";

            return new { r.Letter, RangeText = rangeText + colorHint, GradeColor = gradeColor };
        }).ToList();
    }

    // Resolves the display color for a grade range, using custom hex when available — ISSUE-59
    private static Color ResolveColor(GradeRange r)
    {
        if (!string.IsNullOrEmpty(r.HexColor))
        {
            try { return Color.FromArgb(r.HexColor); }
            catch { /* fall through to default */ }
        }
        return r.Letter switch
        {
            "A" => Colors.Green,
            "B" => Colors.Blue,
            "C" => Colors.DarkGoldenrod,
            "D" => Colors.OrangeRed,
            _ => Colors.Red
        };
    }

    private async void OnAddRangeClicked(object? sender, EventArgs e)
    {
        if (_course == null) return;
        string letter = await DisplayPromptAsync("Add Grade Range", "Letter (e.g. A, B+):") ?? "";
        if (string.IsNullOrWhiteSpace(letter)) return;
        string minStr = await DisplayPromptAsync("Add Grade Range", "Minimum percentage:", keyboard: Keyboard.Numeric) ?? "";
        if (!double.TryParse(minStr, out double min)) return;
        // optional hex color — ISSUE-59
        string hex = await DisplayPromptAsync("Add Grade Range", "Hex color (e.g. #27AE60, leave blank for default):") ?? "";

        _course.GradeRanges.RemoveAll(r => r.Letter == letter);
        _course.GradeRanges.Add(new GradeRange(letter, min)
        {
            HexColor = string.IsNullOrWhiteSpace(hex) ? null : hex.Trim()
        });
        Refresh();
    }

    private async void OnEditRangeClicked(object? sender, EventArgs e)
    {
        if (sender is not Button btn || _course == null) return;
        string letter = (string)btn.CommandParameter;
        var range = _course.GradeRanges.Find(r => r.Letter == letter);
        if (range == null) return;

        string minStr = await DisplayPromptAsync("Edit Grade Range",
            $"Minimum percentage for {letter}:",
            initialValue: range.MinPercent.ToString("F0"),
            keyboard: Keyboard.Numeric) ?? "";
        if (double.TryParse(minStr, out double min))
            range.MinPercent = min;

        // Edit hex color — ISSUE-59
        string hex = await DisplayPromptAsync("Edit Grade Range",
            "Hex color (e.g. #27AE60, leave blank to clear):",
            initialValue: range.HexColor ?? "") ?? "";
        range.HexColor = string.IsNullOrWhiteSpace(hex) ? null : hex.Trim();

        Refresh();
    }

    private async void OnDeleteRangeClicked(object? sender, EventArgs e)
    {
        if (sender is not Button btn || _course == null) return;
        string letter = (string)btn.CommandParameter;
        bool confirmed = await DisplayAlertAsync("Delete", $"Remove grade range for '{letter}'?", "Delete", "Cancel");
        if (!confirmed) return;
        _course.GradeRanges.RemoveAll(r => r.Letter == letter);
        Refresh();
    }

    private void OnResetClicked(object? sender, EventArgs e)
    {
        if (_course == null) return;
        _course.GradeRanges.Clear();
        _course.GradeRanges.AddRange(GradeRange.Defaults());
        Refresh();
    }
}
