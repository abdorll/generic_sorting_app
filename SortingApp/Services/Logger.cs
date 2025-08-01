namespace SortingApp.Services;

public static class Logger
{
    public static void LogInfo(string message) =>
        Console.WriteLine($"ℹ️  {message}");

    public static void LogSuccess(string message) =>
        Console.WriteLine($"✅ {message}");

    public static void LogWarning(string message) =>
        Console.WriteLine($"⚠️  {message}");

    public static void LogError(string message) =>
        Console.WriteLine($"❌ {message}");
}
