namespace LMS.Core.Models;

// Represents a semester with start and end dates — ISSUE-54
public class Semester
{
    private static int _nextId = 1;

    public int Id { get; set; }
    public string Name { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    public Semester(string name, DateTime startDate, DateTime endDate)
    {
        Id = _nextId++;
        Name = name;
        StartDate = startDate;
        EndDate = endDate;
    }

    // Needed after loading from JSON so new semesters don't reuse IDs
    public static void ResetCounter(int next) => _nextId = Math.Max(_nextId, next);
}
