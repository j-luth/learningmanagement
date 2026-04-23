using LMS.Core;
using LMS.Core.Models;

namespace MAUI.LMS.Pages.Teacher;

public partial class TeacherSelectionPage : ContentPage
{
    public TeacherSelectionPage()
    {
        InitializeComponent();
        InstructorsCollection.ItemsSource = AppData.Instructors
            .Select(i => new InstructorItem(i))
            .ToList();
    }

    private async void OnInstructorSelected(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not InstructorItem item) return;
        InstructorsCollection.SelectedItem = null;
        await Shell.Current.GoToAsync($"teacher/main?instructorId={item.Id}");
    }

    private async void OnBackClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//main");
    }

    private class InstructorItem(Instructor i)
    {
        public int Id { get; } = i.Id;
        public string Name { get; } = i.Name;
        public string Code { get; } = i.Code;
        public string YearsInfo { get; } = $"{i.YearsOfExperience} years experience";
    }
}
