namespace LearningManagement.Models;

public class Assignment
{
    private static int _nextId = 1;

    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public double AvailablePoints { get; set; }
    public DateTime DueDate { get; set; }
    public List<Submission> Submissions { get; set; } = [];

    public Assignment(string name, string description, double availablePoints, DateTime dueDate)
    {
        Id = _nextId++;
        Name = name;
        Description = description;
        AvailablePoints = availablePoints;
        DueDate = dueDate;
    }

    public Assignment DeepCopy()
    {
        return new Assignment(Name, Description, AvailablePoints, DueDate);
    }
}
