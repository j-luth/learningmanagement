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
        // Build range text: each letter shows "≥X%" and implicitly ends before the next
        GradeRangesCollection.ItemsSource = sorted.Select((r, i) =>
        {
            double max = i == 0 ? 100 : sorted[i - 1].MinPercent;
            string rangeText = r.MinPercent == 0 && i == sorted.Count - 1
                ? $"Below {max:F0}%"
                : $"{r.MinPercent:F0}% – {max:F0}%";

            Color gradeColor = r.Letter switch
            {
                "A" => Colors.Green,
                "B" => Colors.Blue,
                "C" => Colors.DarkGoldenrod,
                "D" => Colors.OrangeRed,
                _ => Colors.Red
            };

            return new { r.Letter, RangeText = rangeText, GradeColor = gradeColor };
        }).ToList();
    }

    private async void OnAddRangeClicked(object? sender, EventArgs e)
    {
        if (_course == null) return;
        string letter = await DisplayPromptAsync("Add Grade Range", "Letter (e.g. A, B+):") ?? "";
        if (string.IsNullOrWhiteSpace(letter)) return;
        string minStr = await DisplayPromptAsync("Add Grade Range", "Minimum percentage:", keyboard: Keyboard.Numeric) ?? "";
        if (!double.TryParse(minStr, out double min)) return;

        _course.GradeRanges.RemoveAll(r => r.Letter == letter);
        _course.GradeRanges.Add(new GradeRange(letter, min));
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

        Refresh();
    }

    private async void OnDeleteRangeClicked(object? sender, EventArgs e)
    {
        if (sender is not Button btn || _course == null) return;
        string letter = (string)btn.CommandParameter;
        bool confirmed = await DisplayAlert("Delete", $"Remove grade range for '{letter}'?", "Delete", "Cancel");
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
