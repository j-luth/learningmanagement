namespace LMS.Core.Models;

public class Submission
{
    private static int _nextId = 1;

    public int Id { get; set; }
    public int StudentId { get; set; }
    public int AssignmentId { get; set; }
    public string Content { get; set; }
    public DateTime SubmissionDate { get; set; }
    public double? PointsEarned { get; set; }
    public string? GradeComment { get; set; }
    public List<string> AttachedFilePaths { get; set; } = [];
    // Comment thread between instructor and student — ISSUE-55
    public List<Comment> Comments { get; set; } = [];

    public Submission(int studentId, int assignmentId, string content)
    {
        Id = _nextId++;
        StudentId = studentId;
        AssignmentId = assignmentId;
        Content = content;
        SubmissionDate = DateTime.Now;
    }

    public static void ResetCounter(int next) => _nextId = Math.Max(_nextId, next);
}
