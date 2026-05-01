using LMS.Core;
using LMS.Core.Models;

namespace MAUI.LMS.Pages.Teacher;

[QueryProperty(nameof(InstructorId), "instructorId")]
[QueryProperty(nameof(CourseId), "courseId")]
public partial class ManageAnnouncementsPage : ContentPage
{
    private Course? _course;

    public string InstructorId { set { } }
    public string CourseId
    {
        set { if (int.TryParse(value, out int id)) _course = AppData.Courses.Find(c => c.Id == id); }
    }

    public ManageAnnouncementsPage()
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
        AnnouncementsCollection.ItemsSource = _course.Announcements
            .OrderByDescending(a => a.PostedDate)
            .Select(a => new { AnnouncementId = a.Id, a.Title, a.Body, a.PostedDate })
            .ToList();
    }

    private async void OnAddAnnouncementClicked(object? sender, EventArgs e)
    {
        if (_course == null) return;
        string title = await DisplayPromptAsync("Post Announcement", "Title:");
        if (string.IsNullOrWhiteSpace(title)) return;
        string body = await DisplayPromptAsync("Post Announcement", "Body:") ?? "";
        _course.Announcements.Add(new Announcement(title, body));
        Refresh();
    }

    private async void OnDeleteClicked(object? sender, EventArgs e)
    {
        if (sender is not Button btn || _course == null) return;
        int id = (int)btn.CommandParameter;
        bool confirmed = await DisplayAlertAsync("Delete", "Delete this announcement?", "Delete", "Cancel");
        if (!confirmed) return;
        _course.Announcements.RemoveAll(a => a.Id == id);
        Refresh();
    }
}
