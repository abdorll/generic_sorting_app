namespace SortingApp.Models;

public class TaskItem
{
    public string Title { get; set; } = string.Empty; // Ensures non-null
    public int Priority { get; set; }
    public DateTime DueDate { get; set; } = DateTime.MinValue; // Optional: avoids null default
    public List<string> Tags { get; set; } = new();
    public Dictionary<string, string> Metadata { get; set; } = new();
}
