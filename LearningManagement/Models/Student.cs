namespace LearningManagement.Models;

public class Student : User
{
    public string Classification { get; set; }

    public Student(string name, string code, string classification) : base(name, code)
    {
        Classification = classification;
    }
}
