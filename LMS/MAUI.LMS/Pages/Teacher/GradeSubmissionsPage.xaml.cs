using LMS.Core;
using LMS.Core.Models;
using MAUI.LMS.Pages;

namespace MAUI.LMS.Pages.Teacher;

[QueryProperty(nameof(InstructorId), "instructorId")]
[QueryProperty(nameof(CourseId), "courseId")]
public partial class GradeSubmissionsPage : ContentPage
{
    private Instructor? _instructor;
    private Course? _course;
    private Assignment? _selectedAssignment;

    public string InstructorId
    {
        set { if (int.TryParse(value, out int id)) _instructor = AppData.Instructors.Find(i => i.Id == id); }
    }

    public string CourseId
    {
        set { if (int.TryParse(value, out int id)) _course = AppData.Courses.Find(c => c.Id == id); }
    }

    public GradeSubmissionsPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (_course == null) return;
        AssignmentPicker.ItemsSource = _course.Assignments
            .Select(a => a is Quiz ? $"[Quiz] {a.Name}" : a.Name)
            .ToList();
    }

    private void OnAssignmentSelected(object? sender, EventArgs e)
    {
        if (_course == null || AssignmentPicker.SelectedIndex < 0) return;
        _selectedAssignment = _course.Assignments[AssignmentPicker.SelectedIndex];
        RefreshSubmissions();
    }

    private void RefreshSubmissions()
    {
        if (_selectedAssignment == null) return;
        SubmissionsCollection.ItemsSource = _selectedAssignment.Submissions
            .Select(sub =>
            {
                var student = AppData.Students.Find(s => s.Id == sub.StudentId);
                string gradeText = sub.PointsEarned.HasValue
                    ? $"{sub.PointsEarned:F1}/{_selectedAssignment.AvailablePoints}"
                    : "Ungraded";
                Color gradeColor = sub.PointsEarned.HasValue ? Colors.Green : Colors.OrangeRed;
                string files = sub.AttachedFilePaths.Count > 0
                    ? $"Attachments: {string.Join(", ", sub.AttachedFilePaths.Select(System.IO.Path.GetFileName))}"
                    : "";
                // For MC quizzes, show the correct answer so teacher has context — ISSUE-60
                string correctAnswerHint = "";
                if (_selectedAssignment is Quiz mcQuiz && mcQuiz.IsMultipleChoice && mcQuiz.CorrectChoiceIndex.HasValue)
                    correctAnswerHint = $"Correct answer: {mcQuiz.Choices[mcQuiz.CorrectChoiceIndex.Value]}";

                // Show comment count in the button label — ISSUE-55
                string commentsLabel = sub.Comments.Count > 0 ? $"Comments ({sub.Comments.Count})" : "Comments";
                return new
                {
                    SubmissionId = sub.Id,
                    StudentName = student?.Name ?? $"Student #{sub.StudentId}",
                    SubmittedDate = $"Submitted: {sub.SubmissionDate:MM/dd/yyyy HH:mm}",
                    sub.Content,
                    GradeText = gradeText,
                    GradeColor = gradeColor,
                    AttachedFiles = files,
                    HasFiles = sub.AttachedFilePaths.Count > 0,
                    CommentsLabel = commentsLabel,
                    CorrectAnswerHint = correctAnswerHint,
                    HasCorrectAnswerHint = !string.IsNullOrEmpty(correctAnswerHint)
                };
            })
            .ToList();
    }

    private async void OnGradeClicked(object? sender, EventArgs e)
    {
        if (sender is not Button btn || _selectedAssignment == null) return;
        int subId = (int)btn.CommandParameter;
        var submission = _selectedAssignment.Submissions.Find(s => s.Id == subId);
        if (submission == null) return;

        string mode = await DisplayActionSheetAsync("Grade by:", "Cancel", null, "Points", "Percentage");
        if (mode == null || mode == "Cancel") return;

        double pts;
        if (mode == "Points")
        {
            string ptsStr = await DisplayPromptAsync("Grade",
                $"Points earned (out of {_selectedAssignment.AvailablePoints}):",
                initialValue: submission.PointsEarned?.ToString("F1") ?? "0",
                keyboard: Keyboard.Numeric) ?? "";
            if (!double.TryParse(ptsStr, out pts)) return;
            pts = Math.Min(pts, _selectedAssignment.AvailablePoints);
        }
        else
        {
            string pctStr = await DisplayPromptAsync("Grade", "Percentage (0-100):",
                keyboard: Keyboard.Numeric) ?? "";
            if (!double.TryParse(pctStr, out double pct)) return;
            pts = _selectedAssignment.AvailablePoints * pct / 100;
        }

        string comment = await DisplayPromptAsync("Grade", "Comment (optional):",
            initialValue: submission.GradeComment ?? "") ?? "";

        submission.PointsEarned = pts;
        submission.GradeComment = comment;

        RefreshSubmissions();
    }

    // Navigate to the comment thread for a submission — ISSUE-55
    private async void OnCommentsClicked(object? sender, EventArgs e)
    {
        if (sender is not Button btn || _instructor == null) return;
        int subId = (int)btn.CommandParameter;
        string name = Uri.EscapeDataString(_instructor.Name);
        await Shell.Current.GoToAsync($"comments?submissionId={subId}&authorName={name}&isInstructor=true");
    }
}
