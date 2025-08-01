using SortingApp.Models;
using SortingApp.Services;
using SortingApp.Utilities;
using Xunit;
using System.Collections.Generic;
using System.Linq;

namespace SortingApp.Tests;

public class SorterTests
{
    [Fact]
    public void SortTasks_ByPriority_ShouldOrderCorrectly()
    {
        var tasks = new[]
        {
            new TaskItem 
            {
                Title = "Design UI", 
                Priority = 3, 
                Tags = new List<string> { "UI", "Frontend" }, 
                Metadata = new Dictionary<string, string> { { "Team", "Design" } } 
            },
            new TaskItem 
            { 
                Title = "Fix Bug", 
                Priority = 1, 
                Tags = new List<string> { "Bug", "Backend", "Urgent" }, 
                Metadata = new Dictionary<string, string> { { "Team", "Backend" } } 
            }
        };

        Sorter.Sort(tasks, Comparators.ByPriority);

        Assert.Equal("Fix Bug", tasks[0].Title);
        Assert.Contains("Urgent", tasks[0].Tags);
        Assert.True(tasks[0].Metadata.ContainsKey("Team"));
    }

    [Fact]
    public void SortTasks_ByTagCount_ShouldPlaceMoreTaggedTaskLast()
    {
        var tasks = new[]
        {
            new TaskItem { Title = "Deploy App", Tags = new List<string> { "DevOps", "Production" } },
            new TaskItem { Title = "Write Docs", Tags = new List<string> { "Docs" } },
            new TaskItem { Title = "Code Review", Tags = new List<string> { "Review", "Collaboration", "Code" } },
        };

        Sorter.Sort(tasks, (a, b) => a.Tags.Count.CompareTo(b.Tags.Count));

        Assert.Equal("Write Docs", tasks[0].Title);   // Fewest tags
        Assert.Equal("Code Review", tasks[2].Title);  // Most tags
    }

    [Fact]
    public void SortPeople_ByAverageSkillRating_ShouldPlaceHighestFirst()
    {
        var people = new[]
        {
            new Person 
            { 
                Name = "Ahmed", 
                Age = 25,
                SkillRatings = new Dictionary<string, int>
                {
                    { "C#", 5 }, { "SQL", 4 }
                }
            },
            new Person 
            { 
                Name = "Salma", 
                Age = 22,
                SkillRatings = new Dictionary<string, int>
                {
                    { "C#", 3 }, { "Flutter", 2 }, { "HTML", 3 }
                }
            }
        };

        // Sort by average skill rating descending
        Sorter.Sort(people, (a, b) =>
        {
            double avgA = a.SkillRatings.Values.Average();
            double avgB = b.SkillRatings.Values.Average();
            return avgB.CompareTo(avgA);
        });

        Assert.Equal("Ahmed", people[0].Name);
    }

    [Fact]
    public void SortPeople_BySkillCount_ShouldWork()
    {
        var people = new[]
        {
            new Person { Name = "Yusuf", Skills = new HashSet<string> { "Java", "Python", "HTML" } },
            new Person { Name = "Khadija", Skills = new HashSet<string> { "JavaScript" } }
        };

        // Sort by number of skills descending
        Sorter.Sort(people, (a, b) => b.Skills.Count.CompareTo(a.Skills.Count));

        Assert.Equal("Yusuf", people[0].Name);
        Assert.Contains("Python", people[0].Skills);
    }
}
