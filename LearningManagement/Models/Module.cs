namespace LearningManagement.Models;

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

    public Module DeepCopy()
    {
        var copy = new Module(Name);
        foreach (var content in Contents)
            copy.Contents.Add(content.DeepCopy());
        return copy;
    }
}
