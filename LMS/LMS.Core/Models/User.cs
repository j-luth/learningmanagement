namespace LMS.Core.Models;

public class User
{
    private static int _nextId = 1;

    public int Id { get; set; }
    public string Name { get; set; }
    public string Code { get; set; }

    public User(string name, string code)
    {
        Id = _nextId++;
        Name = name;
        Code = code;
    }

    public static void ResetCounter(int next) => _nextId = Math.Max(_nextId, next);
}
