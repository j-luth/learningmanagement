using LMS.Core;
using LMS.Core.Models;
using MAUI.LMS.Services;

namespace MAUI.LMS.Pages.Teacher;

// Lets teachers view and set start/stop dates for semesters — ISSUE-54
public partial class ManageSemestersPage : ContentPage
{
    public ManageSemestersPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await Refresh();
    }

    private async Task Refresh()
    {
        // Try to pull from the API first, then fall back to AppData
        bool apiAvailable = await LmsApiService.IsAvailableAsync();
        if (apiAvailable)
        {
            await LmsApiService.SyncSemestersToAppDataAsync();
            ApiStatusLabel.Text = "Connected to API";
            ApiStatusLabel.TextColor = Colors.Green;
        }
        else
        {
            ApiStatusLabel.Text = "API offline — showing local data";
            ApiStatusLabel.TextColor = Colors.OrangeRed;
        }

        SemestersCollection.ItemsSource = AppData.Semesters
            .OrderBy(s => s.StartDate)
            .Select(s => new SemesterItem(s))
            .ToList();
    }

    private async void OnAddSemesterClicked(object? sender, EventArgs e)
    {
        string name = await DisplayPromptAsync("Add Semester", "Semester name (e.g. Fall 2025):");
        if (string.IsNullOrWhiteSpace(name)) return;

        string startStr = await DisplayPromptAsync("Add Semester", "Start date (MM/DD/YYYY):",
            initialValue: DateTime.Now.ToString("MM/dd/yyyy"));
        if (!DateTime.TryParse(startStr, out DateTime start)) return;

        string endStr = await DisplayPromptAsync("Add Semester", "End date (MM/DD/YYYY):",
            initialValue: start.AddMonths(4).ToString("MM/dd/yyyy"));
        if (!DateTime.TryParse(endStr, out DateTime end)) return;

        // Try the API first
        var created = await LmsApiService.CreateSemesterAsync(name, start, end);
        if (created != null)
        {
            AppData.Semesters.Add(created);
        }
        else
        {
            // API isn't running, just add locally
            AppData.Semesters.Add(new Semester(name, start, end));
        }

        await Refresh();
    }

    private async void OnEditClicked(object? sender, EventArgs e)
    {
        if (sender is not Button btn) return;
        int id = (int)btn.CommandParameter;
        var sem = AppData.Semesters.Find(s => s.Id == id);
        if (sem == null) return;

        string name = await DisplayPromptAsync("Edit Semester", "Name:", initialValue: sem.Name) ?? sem.Name;
        if (string.IsNullOrWhiteSpace(name)) return;

        string startStr = await DisplayPromptAsync("Edit Semester", "Start date (MM/DD/YYYY):",
            initialValue: sem.StartDate.ToString("MM/dd/yyyy")) ?? sem.StartDate.ToString("MM/dd/yyyy");
        if (!DateTime.TryParse(startStr, out DateTime start)) start = sem.StartDate;

        string endStr = await DisplayPromptAsync("Edit Semester", "End date (MM/DD/YYYY):",
            initialValue: sem.EndDate.ToString("MM/dd/yyyy")) ?? sem.EndDate.ToString("MM/dd/yyyy");
        if (!DateTime.TryParse(endStr, out DateTime end)) end = sem.EndDate;

        bool updated = await LmsApiService.UpdateSemesterAsync(id, name, start, end);
        // Update local data regardless
        sem.Name = name;
        sem.StartDate = start;
        sem.EndDate = end;

        await Refresh();
    }

    private async void OnDeleteClicked(object? sender, EventArgs e)
    {
        if (sender is not Button btn) return;
        int id = (int)btn.CommandParameter;
        var sem = AppData.Semesters.Find(s => s.Id == id);
        if (sem == null) return;

        bool confirmed = await DisplayAlertAsync("Delete Semester", $"Remove '{sem.Name}'?", "Delete", "Cancel");
        if (!confirmed) return;

        await LmsApiService.DeleteSemesterAsync(id);
        AppData.Semesters.RemoveAll(s => s.Id == id);
        await Refresh();
    }

    private class SemesterItem(Semester s)
    {
        public int SemesterId { get; } = s.Id;
        public string Name { get; } = s.Name;
        public string DateRange { get; } = $"{s.StartDate:MM/dd/yyyy} – {s.EndDate:MM/dd/yyyy}";
    }
}
