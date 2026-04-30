namespace LMS.Core.Models;

public class Student : User
{
    public string Classification { get; set; }
    // used to send assignment notifications — ISSUE-58
    public string Email { get; set; } = "";

    public Student(string name, string code, string classification) : base(name, code)
    {
        Classification = classification;
    }
}
