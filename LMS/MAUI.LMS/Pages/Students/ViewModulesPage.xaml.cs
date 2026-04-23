using LMS.Core;
using LMS.Core.Models;

namespace MAUI.LMS.Pages.Students;

[QueryProperty(nameof(StudentId), "studentId")]
[QueryProperty(nameof(CourseId), "courseId")]
public partial class ViewModulesPage : ContentPage
{
    private Student? _student;
    private Course? _course;

    public string StudentId
    {
        set { if (int.TryParse(value, out int id)) _student = AppData.Students.Find(s => s.Id == id); }
    }

    public string CourseId
    {
        set { if (int.TryParse(value, out int id)) _course = AppData.Courses.Find(c => c.Id == id); }
    }

    public ViewModulesPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (_course == null) return;

        ModulesLayout.Children.Clear();

        if (_course.Modules.Count == 0)
        {
            ModulesLayout.Children.Add(new Label { Text = "No modules available.", TextColor = Colors.Gray });
            return;
        }

        foreach (var module in _course.Modules)
        {
            var moduleLabel = new Label
            {
                Text = module.Name,
                FontSize = 16,
                FontAttributes = FontAttributes.Bold,
                Margin = new Thickness(0, 8, 0, 4)
            };
            ModulesLayout.Children.Add(moduleLabel);

            if (module.Contents.Count == 0)
            {
                ModulesLayout.Children.Add(new Label { Text = "  (no content)", TextColor = Colors.Gray, FontSize = 13 });
                continue;
            }

            foreach (var content in module.Contents)
            {
                var border = new Border
                {
                    Stroke = Colors.LightGray,
                    StrokeThickness = 1,
                    Padding = new Thickness(12),
                    Margin = new Thickness(0, 2),
                    StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = 6 }
                };
                border.Content = new Label { Text = content.Describe(), FontSize = 13 };
                ModulesLayout.Children.Add(border);
            }
        }
    }
}
