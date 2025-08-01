using SortingApp.Models;

namespace SortingApp.Utilities;

public static class Comparators
{
    public static Comparison<TaskItem> ByDueDate =>
        (a, b) => a.DueDate.CompareTo(b.DueDate);

    public static Comparison<TaskItem> ByPriority =>
        (a, b) => a.Priority.CompareTo(b.Priority);

    public static Comparison<TaskItem> ByTagCount =>
        (a, b) => a.Tags.Count.CompareTo(b.Tags.Count);

    public static Comparison<Person> ByAgeDescending =>
        (a, b) => b.Age.CompareTo(a.Age);

    public static Comparison<Person> ByCreativityScore =>
        (a, b) =>
        {
            int aCreativity = a.SkillRatings.TryGetValue("creativity", out var aScore) ? aScore : 0;
            int bCreativity = b.SkillRatings.TryGetValue("creativity", out var bScore) ? bScore : 0;
            return bCreativity.CompareTo(aCreativity); // Descending
        };
}
