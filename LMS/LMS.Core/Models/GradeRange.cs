namespace LMS.Core.Models;

public class GradeRange
{
    public string Letter { get; set; }
    public double MinPercent { get; set; }
    // optional custom hex color teachers can assign — ISSUE-59
    public string? HexColor { get; set; }

    public GradeRange(string letter, double minPercent)
    {
        Letter = letter;
        MinPercent = minPercent;
    }

    public static List<GradeRange> Defaults() =>
    [
        new("A", 90),
        new("B", 80),
        new("C", 70),
        new("D", 60),
        new("F", 0),
    ];
}
