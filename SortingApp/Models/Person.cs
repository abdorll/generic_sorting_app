namespace SortingApp.Models;

public class Person
{
    public string Name { get; set; } = string.Empty; // Prevents null warning
    public int Age { get; set; }
    public HashSet<string> Skills { get; set; } = new();
    public Dictionary<string, int> SkillRatings { get; set; } = new();
}
