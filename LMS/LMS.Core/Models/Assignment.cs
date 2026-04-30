using System.Text.Json.Serialization;

namespace LMS.Core.Models;

// JsonPolymorphic lets System.Text.Json serialize/deserialize Quiz correctly
[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
[JsonDerivedType(typeof(Assignment), "assignment")]
[JsonDerivedType(typeof(Quiz), "quiz")]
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

    public static void ResetCounter(int next) => _nextId = Math.Max(_nextId, next);

    public virtual Assignment DeepCopy() =>
        new(Name, Description, AvailablePoints, DueDate);
}

public class Quiz : Assignment
{
    public string Question { get; set; }
    // populated when the quiz is multiple choice — ISSUE-60
    public List<string> Choices { get; set; } = [];
    public int? CorrectChoiceIndex { get; set; }

    public bool IsMultipleChoice => Choices.Count > 0;

    public Quiz(string name, string description, double availablePoints, DateTime dueDate, string question)
        : base(name, description, availablePoints, dueDate)
    {
        Question = question;
    }

    public override Assignment DeepCopy() =>
        new Quiz(Name, Description, AvailablePoints, DueDate, Question)
        {
            Choices = new List<string>(Choices),
            CorrectChoiceIndex = CorrectChoiceIndex
        };
}
