using SortingApp.Demos;
using SortingApp.Services;

class Program
{
    static void Main(string[] args)
    {
        Logger.LogInfo("🚀 Starting SortingApp...");
        SortDemo.Run();
        Logger.LogInfo("🏁 Done!");
    }
}
