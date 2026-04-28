namespace LMS.Core.Models;

public class Module
{
    private static int _nextId = 1;

    public int Id { get; set; }
    public string Name { get; set; }
    public List<ModuleContent> Contents { get; set; } = [];

    public Module(string name)
    {
        Id = _nextId++;
        Name = name;
    }

    public static void ResetCounter(int next) => _nextId = Math.Max(_nextId, next);

    public Module DeepCopy()
    {
        var copy = new Module(Name);
        foreach (var content in Contents)
            copy.Contents.Add(content.DeepCopy());
        return copy;
    }
}
