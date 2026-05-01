using LMS.Core;
using LMS.Core.Models;
using MAUI.LMS.Services;

namespace MAUI.LMS.Pages.Teacher;

[QueryProperty(nameof(InstructorId), "instructorId")]
[QueryProperty(nameof(CourseId), "courseId")]
public partial class ManageAssignmentsPage : ContentPage
{
    private Course? _course;

    public string InstructorId { set { } }
    public string CourseId
    {
        set { if (int.TryParse(value, out int id)) _course = AppData.Courses.Find(c => c.Id == id); }
    }

    public ManageAssignmentsPage()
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
        AssignmentsCollection.ItemsSource = _course.Assignments
            .Select(a => new AssignmentItem(a))
            .ToList();
    }

    private async void OnAddAssignmentClicked(object? sender, EventArgs e)
    {
        if (_course == null) return;
        await CreateAssignment(isQuiz: false);
    }

    private async void OnAddQuizClicked(object? sender, EventArgs e)
    {
        if (_course == null) return;
        await CreateAssignment(isQuiz: true);
    }

    private async Task CreateAssignment(bool isQuiz)
    {
        if (_course == null) return;
        string label = isQuiz ? "Quiz" : "Assignment";

        string name = await DisplayPromptAsync($"Add {label}", "Name:");
        if (string.IsNullOrWhiteSpace(name)) return;
        string desc = await DisplayPromptAsync($"Add {label}", "Description:") ?? "";
        string ptsStr = await DisplayPromptAsync($"Add {label}", "Available points:", keyboard: Keyboard.Numeric) ?? "100";
        if (!double.TryParse(ptsStr, out double pts)) pts = 100;
        string dateStr = await DisplayPromptAsync($"Add {label}", "Due date (MM/DD/YYYY):", initialValue: DateTime.Now.AddDays(7).ToString("MM/dd/yyyy")) ?? "";
        if (!DateTime.TryParse(dateStr, out DateTime due)) due = DateTime.Now.AddDays(7);

        Assignment newAssignment;
        if (isQuiz)
        {
            string question = await DisplayPromptAsync("Add Quiz", "Quiz question:") ?? "";
            var quiz = new Quiz(name, desc, pts, due, question);

            // Ask if it should be multiple choice — ISSUE-60
            bool isMC = await DisplayAlertAsync("Multiple Choice?",
                "Should students pick from multiple choice answers?",
                "Yes — Multiple Choice", "No — Free Text");

            if (isMC)
                await ConfigureMultipleChoice(quiz);

            newAssignment = quiz;
        }
        else
        {
            newAssignment = new Assignment(name, desc, pts, due);
        }

        _course.Assignments.Add(newAssignment);
        Refresh();

        // Email enrolled students about the new assignment — ISSUE-58
        int sent = await EmailService.SendNewAssignmentNotificationAsync(newAssignment, _course);
        if (EmailService.IsConfigured)
            await DisplayAlertAsync("Emails Sent", $"Notified {sent} student(s) by email.", "OK");
    }

    // Prompts the teacher to set up multiple choice options on a quiz — ISSUE-60
    private async Task ConfigureMultipleChoice(Quiz quiz)
    {
        var choices = new List<string>();

        await DisplayAlertAsync("Multiple Choice", "You'll be prompted to enter each answer option. Leave blank when you're done adding choices.", "OK");

        while (true)
        {
            string choice = await DisplayPromptAsync("Add Choice",
                $"Choice {choices.Count + 1} (leave blank to finish):") ?? "";
            if (string.IsNullOrWhiteSpace(choice)) break;
            choices.Add(choice);
        }

        if (choices.Count < 2)
        {
            await DisplayAlertAsync("Not Enough Choices", "Need at least 2 choices for multiple choice. Saving as free-text instead.", "OK");
            return;
        }

        quiz.Choices.AddRange(choices);

        // Pick the correct answer
        string[] options = choices.Select((c, i) => $"{i + 1}. {c}").ToArray();
        string? correct = await DisplayActionSheetAsync("Which is the correct answer?", null, null, options);
        if (correct != null)
        {
            int idx = Array.IndexOf(options, correct);
            if (idx >= 0) quiz.CorrectChoiceIndex = idx;
        }
    }

    private async void OnEditAssignmentClicked(object? sender, EventArgs e)
    {
        if (sender is not Button btn || _course == null) return;
        int id = (int)btn.CommandParameter;
        var a = _course.Assignments.Find(x => x.Id == id);
        if (a == null) return;

        string name = await DisplayPromptAsync("Edit Assignment", "Name:", initialValue: a.Name) ?? a.Name;
        if (!string.IsNullOrWhiteSpace(name)) a.Name = name;
        string desc = await DisplayPromptAsync("Edit Assignment", "Description:", initialValue: a.Description) ?? a.Description;
        a.Description = desc;
        string ptsStr = await DisplayPromptAsync("Edit Assignment", "Available points:", initialValue: a.AvailablePoints.ToString(), keyboard: Keyboard.Numeric) ?? "";
        if (double.TryParse(ptsStr, out double pts)) a.AvailablePoints = pts;
        string dateStr = await DisplayPromptAsync("Edit Assignment", "Due date (MM/DD/YYYY):", initialValue: a.DueDate.ToString("MM/dd/yyyy")) ?? "";
        if (DateTime.TryParse(dateStr, out DateTime due)) a.DueDate = due;

        if (a is Quiz quiz)
        {
            string q = await DisplayPromptAsync("Edit Quiz", "Question:", initialValue: quiz.Question) ?? quiz.Question;
            if (!string.IsNullOrWhiteSpace(q)) quiz.Question = q;

            // Let teacher update multiple choice options — ISSUE-60
            if (quiz.IsMultipleChoice)
            {
                bool redo = await DisplayAlertAsync("Multiple Choice",
                    $"This quiz has {quiz.Choices.Count} choices. Do you want to replace them?",
                    "Yes — Replace Choices", "No — Keep As Is");
                if (redo)
                {
                    quiz.Choices.Clear();
                    quiz.CorrectChoiceIndex = null;
                    await ConfigureMultipleChoice(quiz);
                }
            }
            else
            {
                bool makeMC = await DisplayAlertAsync("Multiple Choice",
                    "This quiz is currently free-text. Make it multiple choice?",
                    "Yes — Add Choices", "No — Keep As Is");
                if (makeMC)
                    await ConfigureMultipleChoice(quiz);
            }
        }

        Refresh();
    }

    private async void OnDeleteAssignmentClicked(object? sender, EventArgs e)
    {
        if (sender is not Button btn || _course == null) return;
        int id = (int)btn.CommandParameter;
        var a = _course.Assignments.Find(x => x.Id == id);
        if (a == null) return;

        bool confirmed = await DisplayAlertAsync("Delete Assignment",
            $"Delete '{a.Name}' and all its submissions?", "Delete", "Cancel");
        if (!confirmed) return;

        // Remove from assignment groups and the course — ISSUE-41
        foreach (var g in _course.AssignmentGroups)
            g.Assignments.RemoveAll(x => x.Id == id);
        _course.Assignments.Remove(a);
        Refresh();
    }

    private class AssignmentItem(Assignment a)
    {
        public int AssignmentId { get; } = a.Id;
        public string DisplayName { get; } = a is Quiz q && q.IsMultipleChoice
            ? $"[MC Quiz] {a.Name}"
            : a is Quiz ? $"[Quiz] {a.Name}" : a.Name;
        public string Info { get; } = $"Due: {a.DueDate:MM/dd/yyyy}  ·  {a.AvailablePoints} pts  ·  {a.Submissions.Count} submission(s)";
    }
}
