using SortingApp.Services;
using System;

namespace SortingApp.Services
{
    public static class Sorter
    {
        public static void Sort<T>(IList<T> list, Comparison<T> comparison)
        {
            int n = list.Count;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    try
                    {
                        if (comparison(list[j], list[j + 1]) > 0)
                        {
                            T temp = list[j];
                            list[j] = list[j + 1];
                            list[j + 1] = temp;
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.LogError($"❌ Error comparing items at index {j}: {ex.Message}");
                    }
                }
            }

            Logger.LogSuccess("✅ Sorting completed!");
        }
    }
}
