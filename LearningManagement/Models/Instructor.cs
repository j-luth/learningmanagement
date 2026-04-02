namespace LearningManagement.Models;

public class Instructor : User
{
    public int YearsOfExperience { get; set; }

    public Instructor(string name, string code, int yearsOfExperience) : base(name, code)
    {
        YearsOfExperience = yearsOfExperience;
    }
}
