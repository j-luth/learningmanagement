using LMS.Core;
using LMS.Core.Models;

namespace MAUI.LMS.Pages.Students;

[QueryProperty(nameof(StudentId), "studentId")]
[QueryProperty(nameof(CourseId), "courseId")]
public partial class SubmitAssignmentPage : ContentPage
{
    private Student? _student;
    private Course? _course;
    private Assignment? _selectedAssignment;
    private readonly List<string> _attachedFiles = [];
    // tracks which MC choice button is selected — ISSUE-60
    private int _selectedChoiceIndex = -1;

    public string StudentId
    {
        set { if (int.TryParse(value, out int id)) _student = AppData.Students.Find(s => s.Id == id); }
    }

    public string CourseId
    {
        set { if (int.TryParse(value, out int id)) _course = AppData.Courses.Find(c => c.Id == id); }
    }

    public SubmitAssignmentPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (_student == null || _course == null) return;

        _attachedFiles.Clear();
        AttachedFilesCollection.ItemsSource = null;
        DetailsSection.IsVisible = false;
        ResponseEditor.Text = string.Empty;
        _selectedChoiceIndex = -1;

        AssignmentPicker.ItemsSource = _course.Assignments
            .Select(a =>
            {
                if (a is Quiz q && q.IsMultipleChoice) return $"[MC Quiz] {a.Name}";
                if (a is Quiz) return $"[Quiz] {a.Name}";
                return a.Name;
            })
            .ToList();
    }

    private void OnAssignmentSelected(object? sender, EventArgs e)
    {
        if (_course == null || AssignmentPicker.SelectedIndex < 0) return;

        _selectedAssignment = _course.Assignments[AssignmentPicker.SelectedIndex];
        _selectedChoiceIndex = -1;
        DetailsSection.IsVisible = true;

        AssignmentTitleLabel.Text = _selectedAssignment.Name;
        AssignmentDueLabel.Text = $"Due: {_selectedAssignment.DueDate:MM/dd/yyyy}  ·  {_selectedAssignment.AvailablePoints} pts";
        AssignmentDescLabel.Text = _selectedAssignment.Description;

        bool isMC = _selectedAssignment is Quiz q2 && q2.IsMultipleChoice;

        // Quiz question — ISSUE-49
        if (_selectedAssignment is Quiz quiz)
        {
            QuizQuestionLabel.Text = $"Question: {quiz.Question}";
            QuizQuestionLabel.IsVisible = true;
        }
        else
        {
            QuizQuestionLabel.IsVisible = false;
        }

        // Toggle multiple choice vs free-text — ISSUE-60
        ChoicesSection.IsVisible = isMC;
        ResponseLabel.IsVisible = !isMC;
        ResponseEditor.IsVisible = !isMC;

        if (isMC && _selectedAssignment is Quiz mcQuiz)
            BuildChoiceButtons(mcQuiz);

        // Pre-fill existing submission if any
        if (_student != null)
        {
            var existing = _selectedAssignment.Submissions.Find(s => s.StudentId == _student.Id);
            if (existing != null)
            {
                if (isMC && _selectedAssignment is Quiz mcQ)
                {
                    // Re-select their previous choice
                    int prevIdx = mcQ.Choices.IndexOf(existing.Content);
                    if (prevIdx >= 0) SelectChoice(prevIdx);
                }
                else
                {
                    ResponseEditor.Text = existing.Content;
                    _attachedFiles.Clear();
                    _attachedFiles.AddRange(existing.AttachedFilePaths);
                    AttachedFilesCollection.ItemsSource = new List<string>(_attachedFiles);
                }
            }
            else
            {
                ResponseEditor.Text = string.Empty;
                _attachedFiles.Clear();
                AttachedFilesCollection.ItemsSource = null;
            }
        }
    }

    // Builds a button for each choice option — ISSUE-60
    private void BuildChoiceButtons(Quiz quiz)
    {
        ChoiceButtonsLayout.Children.Clear();
        for (int i = 0; i < quiz.Choices.Count; i++)
        {
            int idx = i;  // capture for lambda
            var btn = new Button
            {
                Text = $"{(char)('A' + i)}.  {quiz.Choices[i]}",
                BackgroundColor = Color.FromArgb("#F0F0F0"),
                TextColor = Colors.Black,
                HorizontalOptions = LayoutOptions.Fill,
                CornerRadius = 8,
                HeightRequest = 44,
                FontSize = 14
            };
            btn.Clicked += (s, e) => SelectChoice(idx);
            ChoiceButtonsLayout.Children.Add(btn);
        }
    }

    // Highlights the selected choice and un-highlights the rest
    private void SelectChoice(int idx)
    {
        _selectedChoiceIndex = idx;
        for (int i = 0; i < ChoiceButtonsLayout.Children.Count; i++)
        {
            if (ChoiceButtonsLayout.Children[i] is Button b)
            {
                b.BackgroundColor = i == idx ? Color.FromArgb("#2E86AB") : Color.FromArgb("#F0F0F0");
                b.TextColor = i == idx ? Colors.White : Colors.Black;
            }
        }
    }

    private async void OnAttachFileClicked(object? sender, EventArgs e)
    {
        // ISSUE-50: file upload
        try
        {
            var result = await FilePicker.Default.PickMultipleAsync(PickOptions.Default);
            if (result == null) return;

            foreach (var file in result)
            {
                string path = file?.FullPath ?? file?.FileName ?? "";
                if (!string.IsNullOrEmpty(path) && !_attachedFiles.Contains(path))
                    _attachedFiles.Add(path);
            }

            AttachedFilesCollection.ItemsSource = null;
            AttachedFilesCollection.ItemsSource = new List<string>(_attachedFiles);
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", $"Could not pick file: {ex.Message}", "OK");
        }
    }

    private async void OnSubmitClicked(object? sender, EventArgs e)
    {
        if (_student == null || _course == null || _selectedAssignment == null) return;

        bool isMC = _selectedAssignment is Quiz q && q.IsMultipleChoice;
        string content;

        if (isMC)
        {
            if (_selectedChoiceIndex < 0)
            {
                await DisplayAlertAsync("Validation", "Please select an answer before submitting.", "OK");
                return;
            }
            // store the choice text as the submission content so it's readable
            content = ((Quiz)_selectedAssignment).Choices[_selectedChoiceIndex];
        }
        else
        {
            content = ResponseEditor.Text?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(content) && _attachedFiles.Count == 0)
            {
                await DisplayAlertAsync("Validation", "Please enter a response or attach at least one file.", "OK");
                return;
            }
        }

        var existing = _selectedAssignment.Submissions.Find(s => s.StudentId == _student.Id);
        if (existing != null)
        {
            existing.Content = content;
            existing.SubmissionDate = DateTime.Now;
            existing.AttachedFilePaths.Clear();
            existing.AttachedFilePaths.AddRange(_attachedFiles);
            // re-grade if MC
            if (isMC) AutoGradeMC(existing, (Quiz)_selectedAssignment);
        }
        else
        {
            var submission = new Submission(_student.Id, _selectedAssignment.Id, content);
            submission.AttachedFilePaths.AddRange(_attachedFiles);
            // auto-grade multiple choice on submission — ISSUE-60
            if (isMC) AutoGradeMC(submission, (Quiz)_selectedAssignment);
            _selectedAssignment.Submissions.Add(submission);
        }

        await DisplayAlertAsync("Success", "Your submission has been saved.", "OK");
        await Shell.Current.GoToAsync("..");
    }

    // Full credit if correct answer, zero if wrong — ISSUE-60
    private static void AutoGradeMC(Submission submission, Quiz quiz)
    {
        if (!quiz.CorrectChoiceIndex.HasValue) return;
        string correctText = quiz.Choices[quiz.CorrectChoiceIndex.Value];
        submission.PointsEarned = submission.Content == correctText ? quiz.AvailablePoints : 0;
        submission.GradeComment = submission.PointsEarned > 0
            ? "Auto-graded: correct!"
            : $"Auto-graded: correct answer was '{correctText}'";
    }
}
