namespace LearningManagement.Menus;

public static class MainMenu
{
    public static void Show()
    {
        while (true)
        {
            MenuHelper.PrintHeader("Learning Management System");
            Console.WriteLine("  1. I am a Teacher");
            Console.WriteLine("  2. I am a Student");
            Console.WriteLine("  3. Exit");

            int choice = MenuHelper.ReadInt("\nSelect: ");
            switch (choice)
            {
                case 1:
                    TeacherMenu.SelectInstructor();
                    break;
                case 2:
                    StudentMenu.SelectStudent();
                    break;
                case 3:
                    Console.WriteLine("Goodbye!");
                    return;
                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
        }
    }
}
