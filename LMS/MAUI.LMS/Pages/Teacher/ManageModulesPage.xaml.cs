using LMS.Core;
using LMS.Core.Models;

namespace MAUI.LMS.Pages.Teacher;

[QueryProperty(nameof(InstructorId), "instructorId")]
[QueryProperty(nameof(CourseId), "courseId")]
public partial class ManageModulesPage : ContentPage
{
    private Course? _course;

    public string InstructorId { set { } }
    public string CourseId
    {
        set { if (int.TryParse(value, out int id)) _course = AppData.Courses.Find(c => c.Id == id); }
    }

    public ManageModulesPage()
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
        ModulesCollection.ItemsSource = _course.Modules
            .Select(m => new { ModuleId = m.Id, m.Name, ContentSummary = $"{m.Contents.Count} item(s)" })
            .ToList();
    }

    private async void OnAddModuleClicked(object? sender, EventArgs e)
    {
        if (_course == null) return;
        string name = await DisplayPromptAsync("Add Module", "Module name:");
        if (string.IsNullOrWhiteSpace(name)) return;
        _course.Modules.Add(new Module(name));
        Refresh();
    }

    private async void OnDeleteModuleClicked(object? sender, EventArgs e)
    {
        if (sender is not Button btn || _course == null) return;
        int id = (int)btn.CommandParameter;
        var module = _course.Modules.Find(m => m.Id == id);
        if (module == null) return;

        bool confirmed = await DisplayAlertAsync("Delete Module", $"Delete '{module.Name}' and all its content?", "Delete", "Cancel");
        if (!confirmed) return;

        _course.Modules.Remove(module);
        Refresh();
    }

    private async void OnManageContentClicked(object? sender, EventArgs e)
    {
        if (sender is not Button btn || _course == null) return;
        int moduleId = (int)btn.CommandParameter;
        var module = _course.Modules.Find(m => m.Id == moduleId);
        if (module == null) return;

        // Inline content management via action sheets and prompts — ISSUE-42
        bool keepGoing = true;
        while (keepGoing)
        {
            var contentNames = module.Contents.Select((c, i) => $"{i + 1}. {c.Describe()}").ToArray();
            string[] options = ["Add Page", "Add File", "Add Assignment", .. contentNames.Select(n => $"Edit: {n}"), .. contentNames.Select(n => $"Remove: {n}"), "Done"];
            string? action = await DisplayActionSheetAsync($"Module: {module.Name}", null, null, options);

            if (action == null || action == "Done") { keepGoing = false; break; }

            if (action == "Add Page")
            {
                string text = await DisplayPromptAsync("Add Page", "Page content:") ?? "";
                if (!string.IsNullOrWhiteSpace(text)) module.Contents.Add(new ModulePage(text));
            }
            else if (action == "Add File")
            {
                string fileName = await DisplayPromptAsync("Add File", "File name:") ?? "";
                string filePath = await DisplayPromptAsync("Add File", "File path:") ?? "";
                if (!string.IsNullOrWhiteSpace(fileName)) module.Contents.Add(new ModuleFile(fileName, filePath));
            }
            else if (action == "Add Assignment")
            {
                if (_course.Assignments.Count == 0)
                { await DisplayAlertAsync("Add Assignment", "No assignments in this course.", "OK"); continue; }

                string[] assignmentNames = _course.Assignments.Select(a => a.Name).ToArray();
                string? chosen = await DisplayActionSheetAsync("Select assignment:", "Cancel", null, assignmentNames);
                if (chosen == null || chosen == "Cancel") continue;
                var assignment = _course.Assignments.Find(a => a.Name == chosen);
                if (assignment != null) module.Contents.Add(new ModuleAssignment(assignment));
            }
            else if (action.StartsWith("Edit: "))
            {
                string prefix = "Edit: ";
                int dotIdx = action.IndexOf('.', prefix.Length);
                if (dotIdx > 0 && int.TryParse(action[prefix.Length..dotIdx], out int idx) && idx >= 1 && idx <= module.Contents.Count)
                {
                    var content = module.Contents[idx - 1];
                    if (content is ModulePage page)
                    {
                        string newText = await DisplayPromptAsync("Edit Page", "Content:", initialValue: page.Content) ?? page.Content;
                        if (!string.IsNullOrWhiteSpace(newText)) page.Content = newText;
                    }
                    else if (content is ModuleFile file)
                    {
                        string newName = await DisplayPromptAsync("Edit File", "File name:", initialValue: file.FileName) ?? file.FileName;
                        string newPath = await DisplayPromptAsync("Edit File", "File path:", initialValue: file.FilePath) ?? file.FilePath;
                        if (!string.IsNullOrWhiteSpace(newName)) file.FileName = newName;
                        if (!string.IsNullOrWhiteSpace(newPath)) file.FilePath = newPath;
                    }
                }
            }
            else if (action.StartsWith("Remove: "))
            {
                string prefix = "Remove: ";
                int dotIdx = action.IndexOf('.', prefix.Length);
                if (dotIdx > 0 && int.TryParse(action[prefix.Length..dotIdx], out int idx) && idx >= 1 && idx <= module.Contents.Count)
                    module.Contents.RemoveAt(idx - 1);
            }
        }
        Refresh();
    }
}
