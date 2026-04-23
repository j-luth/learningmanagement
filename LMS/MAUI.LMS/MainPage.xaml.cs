namespace MAUI.LMS;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnTeacherClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("teacher/select");
    }

    private async void OnStudentClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("student/select");
    }
}
