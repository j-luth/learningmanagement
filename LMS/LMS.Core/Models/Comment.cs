namespace LMS.Core.Models;

// A single message in the instructor/student conversation on a submission — ISSUE-55
public class Comment
{
    private static int _nextId = 1;

    public int Id { get; set; }
    public string AuthorName { get; set; }
    public bool IsInstructor { get; set; }
    public string Body { get; set; }
    public DateTime PostedDate { get; set; }

    public Comment(string authorName, bool isInstructor, string body)
    {
        Id = _nextId++;
        AuthorName = authorName;
        IsInstructor = isInstructor;
        Body = body;
        PostedDate = DateTime.Now;
    }

    public static void ResetCounter(int next) => _nextId = Math.Max(_nextId, next);
}
