using LMS.Core;
using LMS.Core.Models;

namespace MAUI.LMS.Pages.Students;

public partial class StudentSelectionPage : ContentPage
{
    public StudentSelectionPage()
    {
        InitializeComponent();
        StudentsCollection.ItemsSource = AppData.Students;
    }

    private async void OnStudentSelected(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not global::LMS.Core.Models.Student student) return;
        StudentsCollection.SelectedItem = null;
        await Shell.Current.GoToAsync($"student/courses?studentId={student.Id}");
    }

    private async void OnBackClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//main");
    }
}
