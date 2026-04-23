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

        AssignmentPicker.ItemsSource = _course.Assignments
            .Select(a => a is Quiz ? $"[Quiz] {a.Name}" : a.Name)
            .ToList();
    }

    private void OnAssignmentSelected(object? sender, EventArgs e)
    {
        if (_course == null || AssignmentPicker.SelectedIndex < 0) return;

        _selectedAssignment = _course.Assignments[AssignmentPicker.SelectedIndex];
        DetailsSection.IsVisible = true;

        AssignmentTitleLabel.Text = _selectedAssignment.Name;
        AssignmentDueLabel.Text = $"Due: {_selectedAssignment.DueDate:MM/dd/yyyy}  ·  {_selectedAssignment.AvailablePoints} pts";
        AssignmentDescLabel.Text = _selectedAssignment.Description;

        // Quiz: show question — ISSUE-49
        if (_selectedAssignment is Quiz quiz)
        {
            QuizQuestionLabel.Text = $"Question: {quiz.Question}";
            QuizQuestionLabel.IsVisible = true;
        }
        else
        {
            QuizQuestionLabel.IsVisible = false;
        }

        // Pre-fill existing submission if any
        if (_student != null)
        {
            var existing = _selectedAssignment.Submissions.Find(s => s.StudentId == _student.Id);
            if (existing != null)
            {
                ResponseEditor.Text = existing.Content;
                _attachedFiles.Clear();
                _attachedFiles.AddRange(existing.AttachedFilePaths);
                AttachedFilesCollection.ItemsSource = new List<string>(_attachedFiles);
            }
            else
            {
                ResponseEditor.Text = string.Empty;
                _attachedFiles.Clear();
                AttachedFilesCollection.ItemsSource = null;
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
                if (!_attachedFiles.Contains(file.FullPath))
                    _attachedFiles.Add(file.FullPath);
            }

            AttachedFilesCollection.ItemsSource = null;
            AttachedFilesCollection.ItemsSource = new List<string>(_attachedFiles);
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Could not pick file: {ex.Message}", "OK");
        }
    }

    private async void OnSubmitClicked(object? sender, EventArgs e)
    {
        if (_student == null || _course == null || _selectedAssignment == null) return;

        string content = ResponseEditor.Text?.Trim() ?? string.Empty;
        if (string.IsNullOrEmpty(content) && _attachedFiles.Count == 0)
        {
            await DisplayAlert("Validation", "Please enter a response or attach at least one file.", "OK");
            return;
        }

        var existing = _selectedAssignment.Submissions.Find(s => s.StudentId == _student.Id);
        if (existing != null)
        {
            existing.Content = content;
            existing.SubmissionDate = DateTime.Now;
            existing.AttachedFilePaths.Clear();
            existing.AttachedFilePaths.AddRange(_attachedFiles);
        }
        else
        {
            var submission = new Submission(_student.Id, _selectedAssignment.Id, content);
            submission.AttachedFilePaths.AddRange(_attachedFiles);
            _selectedAssignment.Submissions.Add(submission);
        }

        await DisplayAlert("Success", "Your submission has been saved.", "OK");
        await Shell.Current.GoToAsync("..");
    }
}
