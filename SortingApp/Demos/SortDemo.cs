using SortingApp.Models;
using SortingApp.Services;
using SortingApp.Utilities;
using System.Text;

namespace SortingApp.Demos;

public static class SortDemo
{
    public static void Run()
    {
        Console.OutputEncoding = Encoding.UTF8;

        var tasks = new List<TaskItem>
        {
            new TaskItem
            {
                Title = "Complete Project",
                Priority = 3,
                DueDate = DateTime.Today.AddDays(1),
                Tags = new List<string> { "Work", "Urgent", "Busy"},
                Metadata = new Dictionary<string, string> { ["client"] = "ABC Corp", ["phase"] = "Final" }
            },
            new TaskItem
            {
                Title = "Study Algorithms",
                Priority = 1,
                DueDate = DateTime.Today.AddDays(3),
                Tags = new List<string> { "Personal", "Learning" },
                Metadata = new Dictionary<string, string> { ["topic"] = "Sorting", ["status"] = "Pending" }
            },
            new TaskItem
            {
                Title = "Exercise",
                Priority = 2,
                DueDate = DateTime.Today.AddDays(2),
                Tags = new List<string> {"Routine" },
                Metadata = new Dictionary<string, string> { ["duration"] = "30min", ["intensity"] = "High" }
            }
        };

        Logger.LogInfo("📝 Sorting tasks by tag count (ascending)...");
        Sorter.Sort(tasks, Comparators.ByTagCount);

        foreach (var task in tasks)
        {
            Console.WriteLine($"✅ {task.Title} | Priority: {task.Priority} | Tags: {string.Join(", ", task.Tags)}");
        }

        Logger.LogInfo("\n📅 Sorting tasks by due date...");
        Sorter.Sort(tasks, Comparators.ByDueDate);
        foreach (var task in tasks)
        {
            Console.WriteLine($"🗓️ {task.Title} – Due: {task.DueDate.ToString("dd-MM-yyyy")}");

        }

        var people = new List<Person>
        {
            new Person
            {
                Name = "Zainab",
                Age = 20,
                Skills = new HashSet<string> { "C#", "LINQ" },
                SkillRatings = new Dictionary<string, int> { ["leadership"] = 4, ["creativity"] = 3 }
            },
            new Person
            {
                Name = "Ali",
                Age = 24,
                Skills = new HashSet<string> { "Java", "Flutter" },
                SkillRatings = new Dictionary<string, int> { ["leadership"] = 5, ["creativity"] = 4 }
            },
            new Person
            {
                Name = "Yusuf",
                Age = 22,
                Skills = new HashSet<string> { "Python", "AI" },
                SkillRatings = new Dictionary<string, int> { ["leadership"] = 2, ["creativity"] = 5 }
            }
        };

        Logger.LogInfo("\n🧠 Sorting people by creativity score...");
        Sorter.Sort(people, Comparators.ByCreativityScore);

        foreach (var person in people)
        {
            Console.WriteLine($"🎨 {person.Name} – Creativity: {person.SkillRatings["creativity"]} | Skills: {string.Join(", ", person.Skills)}");
        }

        Logger.LogInfo("\n🧓 Sorting people by age descending...");
        Sorter.Sort(people, Comparators.ByAgeDescending);

        foreach (var person in people)
        {
            Console.WriteLine($"👴 {person.Name} – Age: {person.Age}");
        }
    }
}
