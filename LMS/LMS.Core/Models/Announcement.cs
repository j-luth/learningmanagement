namespace LMS.Core.Models;

public class Announcement
{
    private static int _nextId = 1;

    public int Id { get; set; }
    public string Title { get; set; }
    public string Body { get; set; }
    public DateTime PostedDate { get; set; }

    public Announcement(string title, string body)
    {
        Id = _nextId++;
        Title = title;
        Body = body;
        PostedDate = DateTime.Now;
    }
}
