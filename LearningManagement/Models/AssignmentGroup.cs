namespace LearningManagement.Models;

public class AssignmentGroup
{
    private static int _nextId = 1;

    public int Id { get; set; }
    public string Name { get; set; }
    public double Weight { get; set; }
    public List<Assignment> Assignments { get; set; } = [];

    public AssignmentGroup(string name, double weight)
    {
        Id = _nextId++;
        Name = name;
        Weight = weight;
    }

    public double CalculateGroupGrade(int studentId)
    {
        double totalPoints = 0, earnedPoints = 0;
        foreach (var assignment in Assignments)
        {
            var sub = assignment.Submissions.Find(s => s.StudentId == studentId);
            if (sub?.PointsEarned.HasValue == true)
            {
                totalPoints += assignment.AvailablePoints;
                earnedPoints += sub.PointsEarned.Value;
            }
        }
        return totalPoints > 0 ? earnedPoints / totalPoints : 0;
    }

    public AssignmentGroup DeepCopy(List<Assignment> copiedAssignments)
    {
        var copy = new AssignmentGroup(Name, Weight);
        foreach (var a in Assignments)
        {
            var match = copiedAssignments.Find(ca => ca.Name == a.Name);
            if (match != null) copy.Assignments.Add(match);
        }
        return copy;
    }
}
