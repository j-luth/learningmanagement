using LMS.Core;
using LMS.Core.Models;

namespace MAUI.LMS.Pages.Students;

[QueryProperty(nameof(StudentId), "studentId")]
[QueryProperty(nameof(CourseId), "courseId")]
[QueryProperty(nameof(ViewOnly), "viewOnly")]
public partial class ViewGradesPage : ContentPage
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

    public string ViewOnly { get; set; } = "false";

    public ViewGradesPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (_student == null || _course == null) return;

        Title = ViewOnly == "true" ? "Assignments" : "My Grades";

        // Overall grade
        double pct = _course.CalculateCourseGrade(_student.Id);
        string letter = _course.GetLetterGrade(_student.Id);
        OverallLetterLabel.Text = letter;
        OverallPercentLabel.Text = $"{pct:F1}% overall";
        // Use custom grade color if teacher set one — ISSUE-59
        var range = _course.GradeRanges.Find(r => r.Letter == letter);
        if (!string.IsNullOrEmpty(range?.HexColor))
        {
            try { OverallLetterLabel.TextColor = Color.FromArgb(range.HexColor); }
            catch { OverallLetterLabel.TextColor = Colors.Gray; }
        }
        else
        {
            OverallLetterLabel.TextColor = letter switch
            {
                "A" => Colors.Green,
                "B" => Colors.Blue,
                "C" => Colors.DarkGoldenrod,
                "D" => Colors.OrangeRed,
                _ => Colors.Red
            };
        }

        GradesCollection.ItemsSource = _course.Assignments.Select(a =>
        {
            var sub = a.Submissions.Find(s => s.StudentId == _student.Id);
            string gradeText;
            Color gradeColor;

            if (sub == null)
            {
                gradeText = "Not submitted";
                gradeColor = Colors.Gray;
            }
            else if (!sub.PointsEarned.HasValue)
            {
                gradeText = "Pending";
                gradeColor = Colors.OrangeRed;
            }
            else
            {
                double grade = sub.PointsEarned.Value / a.AvailablePoints * 100;
                gradeText = $"{sub.PointsEarned:F1}/{a.AvailablePoints} ({grade:F0}%)";
                gradeColor = grade >= 90 ? Colors.Green : grade >= 80 ? Colors.Blue :
                             grade >= 70 ? Colors.DarkGoldenrod : grade >= 60 ? Colors.OrangeRed : Colors.Red;
            }

            // Comments button info — ISSUE-55
            string commentsLabel = sub != null && sub.Comments.Count > 0
                ? $"Comments ({sub.Comments.Count})"
                : "Comments";

            return new
            {
                AssignmentName = a is Quiz q ? $"[Quiz] {a.Name}" : a.Name,
                DueDate = $"Due: {a.DueDate:MM/dd/yyyy}  ·  {a.AvailablePoints} pts",
                GradeText = gradeText,
                GradeColor = gradeColor,
                Comment = sub?.GradeComment ?? "",
                HasComment = !string.IsNullOrEmpty(sub?.GradeComment),
                HasSubmission = sub != null,
                SubmissionId = sub?.Id ?? 0,
                CommentsLabel = commentsLabel
            };
        }).ToList();
    }

    // Navigate to the comment thread for this submission — ISSUE-55
    private async void OnCommentsClicked(object? sender, EventArgs e)
    {
        if (sender is not Button btn || _student == null) return;
        int subId = (int)btn.CommandParameter;
        string name = Uri.EscapeDataString(_student.Name);
        await Shell.Current.GoToAsync($"comments?submissionId={subId}&authorName={name}&isInstructor=false");
    }
}
