namespace LMS.Core.Models;

public class GradeRange
{
    public string Letter { get; set; }
    public double MinPercent { get; set; }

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
