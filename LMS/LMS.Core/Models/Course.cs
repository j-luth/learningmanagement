namespace LMS.Core.Models;

public class Course
{
    private static int _nextId = 1;

    public int Id { get; set; }
    public string Code { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string Semester { get; set; }
    public string Section { get; set; }
    public Instructor Instructor { get; set; }
    public List<Student> Roster { get; set; } = [];
    public List<Module> Modules { get; set; } = [];
    public List<Assignment> Assignments { get; set; } = [];
    public List<AssignmentGroup> AssignmentGroups { get; set; } = [];
    public List<Announcement> Announcements { get; set; } = [];
    public List<GradeRange> GradeRanges { get; set; } = GradeRange.Defaults();

    public Course(string code, string name, string description, string semester, string section, Instructor instructor)
    {
        Id = _nextId++;
        Code = code;
        Name = name;
        Description = description;
        Semester = semester;
        Section = section;
        Instructor = instructor;
    }

    public double CalculateCourseGrade(int studentId)
    {
        if (AssignmentGroups.Count > 0)
        {
            double totalWeight = AssignmentGroups.Sum(g => g.Weight);
            if (totalWeight == 0) return 0;
            double weightedSum = AssignmentGroups.Sum(g => g.CalculateGroupGrade(studentId) * g.Weight);
            return weightedSum / totalWeight * 100;
        }

        double total = 0, earned = 0;
        foreach (var a in Assignments)
        {
            var sub = a.Submissions.Find(s => s.StudentId == studentId);
            if (sub?.PointsEarned.HasValue == true)
            {
                total += a.AvailablePoints;
                earned += sub.PointsEarned.Value;
            }
        }
        return total > 0 ? earned / total * 100 : 0;
    }

    public string GetLetterGrade(int studentId)
    {
        double pct = CalculateCourseGrade(studentId);
        return GetLetterGradeForPercent(pct);
    }

    public string GetLetterGradeForPercent(double pct)
    {
        var sorted = GradeRanges.OrderByDescending(r => r.MinPercent).ToList();
        foreach (var range in sorted)
        {
            if (pct >= range.MinPercent)
                return range.Letter;
        }
        return GradeRanges.LastOrDefault()?.Letter ?? "F";
    }

    public static void ResetCounter(int next) => _nextId = Math.Max(_nextId, next);

    public Course DeepCopy(Instructor instructor)
    {
        var copy = new Course(Code, Name + " (Copy)", Description, Semester, Section, instructor);

        foreach (var a in Assignments)
            copy.Assignments.Add(a.DeepCopy());

        foreach (var m in Modules)
            copy.Modules.Add(m.DeepCopy());

        foreach (var g in AssignmentGroups)
            copy.AssignmentGroups.Add(g.DeepCopy(copy.Assignments));

        foreach (var r in GradeRanges)
            copy.GradeRanges.Add(new GradeRange(r.Letter, r.MinPercent));

        return copy;
    }
}
