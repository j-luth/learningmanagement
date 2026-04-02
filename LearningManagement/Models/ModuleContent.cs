namespace LearningManagement.Models;

public abstract class ModuleContent
{
    private static int _nextId = 1;
    public int Id { get; set; }

    protected ModuleContent()
    {
        Id = _nextId++;
    }

    public abstract string Describe();
    public abstract ModuleContent DeepCopy();
}

public class ModulePage : ModuleContent
{
    public string Content { get; set; }

    public ModulePage(string content)
    {
        Content = content;
    }

    public override string Describe() => $"[Page] {Content}";
    public override ModuleContent DeepCopy() => new ModulePage(Content);
}

public class ModuleFile : ModuleContent
{
    public string FileName { get; set; }
    public string FilePath { get; set; }

    public ModuleFile(string fileName, string filePath)
    {
        FileName = fileName;
        FilePath = filePath;
    }

    public override string Describe() => $"[File] {FileName} ({FilePath})";

    public void Open()
    {
        if (File.Exists(FilePath))
            Console.WriteLine($"Opening {FilePath}...");
        else
            Console.WriteLine($"File not found: {FilePath}");
    }

    public override ModuleContent DeepCopy() => new ModuleFile(FileName, FilePath);
}

public class ModuleAssignment : ModuleContent
{
    public Assignment Assignment { get; set; }

    public ModuleAssignment(Assignment assignment)
    {
        Assignment = assignment;
    }

    public override string Describe() =>
        $"[Assignment] {Assignment.Name} — Due: {Assignment.DueDate:MM/dd/yyyy}, Points: {Assignment.AvailablePoints}";

    public override ModuleContent DeepCopy() => new ModuleAssignment(Assignment.DeepCopy());
}
