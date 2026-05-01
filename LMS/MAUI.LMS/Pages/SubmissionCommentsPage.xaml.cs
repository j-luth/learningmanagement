using LMS.Core;
using LMS.Core.Models;
using Microsoft.Maui.Controls.Shapes;

namespace MAUI.LMS.Pages;

// Shows the comment thread on a submission — works for both teacher and student — ISSUE-55
[QueryProperty(nameof(SubmissionId), "submissionId")]
[QueryProperty(nameof(AuthorName), "authorName")]
[QueryProperty(nameof(IsInstructorParam), "isInstructor")]
public partial class SubmissionCommentsPage : ContentPage
{
    private Submission? _submission;
    private Assignment? _assignment;
    private bool _isInstructor;

    public string SubmissionId
    {
        set
        {
            if (!int.TryParse(value, out int id)) return;
            // Search all courses to find this submission
            foreach (var course in AppData.Courses)
            {
                foreach (var assignment in course.Assignments)
                {
                    var sub = assignment.Submissions.Find(s => s.Id == id);
                    if (sub != null)
                    {
                        _submission = sub;
                        _assignment = assignment;
                        return;
                    }
                }
            }
        }
    }

    public string AuthorName { get; set; } = "Unknown";

    public string IsInstructorParam
    {
        set { _isInstructor = value == "true"; }
    }

    public SubmissionCommentsPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (_submission == null || _assignment == null) return;

        // Show which assignment and who submitted
        AssignmentLabel.Text = _assignment.Name;
        var student = AppData.Students.Find(s => s.Id == _submission.StudentId);
        SubmittedByLabel.Text = $"Submitted by: {student?.Name ?? $"Student #{_submission.StudentId}"}";

        RenderComments();
    }

    private void RenderComments()
    {
        if (_submission == null) return;

        // Remove all existing comment views (keep the no-comments label)
        var toRemove = CommentsStack.Children
            .Where(v => v != NoCommentsLabel)
            .ToList();
        foreach (var v in toRemove)
            CommentsStack.Remove(v);

        bool hasComments = _submission.Comments.Count > 0;
        NoCommentsLabel.IsVisible = !hasComments;

        foreach (var comment in _submission.Comments)
        {
            // Instructor comments float right and are blue; student comments float left and are gray
            bool rightAlign = comment.IsInstructor;
            var bubble = new Border
            {
                Stroke = new SolidColorBrush(rightAlign ? Color.FromArgb("#2E86AB") : Color.FromArgb("#E0E0E0")),
                StrokeThickness = 1,
                Padding = new Thickness(12, 8),
                StrokeShape = new RoundRectangle { CornerRadius = new CornerRadius(8) },
                HorizontalOptions = rightAlign ? LayoutOptions.End : LayoutOptions.Start,
                MaximumWidthRequest = 280
            };

            var stack = new VerticalStackLayout { Spacing = 3 };
            stack.Children.Add(new Label
            {
                Text = comment.AuthorName,
                FontSize = 11,
                FontAttributes = FontAttributes.Bold,
                TextColor = rightAlign ? Color.FromArgb("#2E86AB") : Colors.Gray
            });
            stack.Children.Add(new Label
            {
                Text = comment.Body,
                FontSize = 13
            });
            stack.Children.Add(new Label
            {
                Text = comment.PostedDate.ToString("MM/dd/yyyy h:mm tt"),
                FontSize = 10,
                TextColor = Colors.Gray
            });

            bubble.Content = stack;
            CommentsStack.Children.Add(bubble);
        }
    }

    private async void OnPostCommentClicked(object? sender, EventArgs e)
    {
        if (_submission == null) return;

        string body = CommentEditor.Text?.Trim() ?? string.Empty;
        if (string.IsNullOrEmpty(body))
        {
            await DisplayAlertAsync("Comment", "Please enter a comment before posting.", "OK");
            return;
        }

        _submission.Comments.Add(new Comment(AuthorName, _isInstructor, body));
        CommentEditor.Text = string.Empty;
        RenderComments();
    }
}
