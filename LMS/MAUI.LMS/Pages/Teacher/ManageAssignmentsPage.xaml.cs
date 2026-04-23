using LMS.Core;
using LMS.Core.Models;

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

        if (isQuiz)
        {
            string question = await DisplayPromptAsync("Add Quiz", "Quiz question:") ?? "";
            _course.Assignments.Add(new Quiz(name, desc, pts, due, question));
        }
        else
        {
            _course.Assignments.Add(new Assignment(name, desc, pts, due));
        }
        Refresh();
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
        }

        Refresh();
    }

    private async void OnDeleteAssignmentClicked(object? sender, EventArgs e)
    {
        if (sender is not Button btn || _course == null) return;
        int id = (int)btn.CommandParameter;
        var a = _course.Assignments.Find(x => x.Id == id);
        if (a == null) return;

        bool confirmed = await DisplayAlert("Delete Assignment",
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
        public string DisplayName { get; } = a is Quiz ? $"[Quiz] {a.Name}" : a.Name;
        public string Info { get; } = $"Due: {a.DueDate:MM/dd/yyyy}  ·  {a.AvailablePoints} pts  ·  {a.Submissions.Count} submission(s)";
    }
}
