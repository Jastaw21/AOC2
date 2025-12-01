using System.Reflection;
using Shared;

namespace _2025
{
    static class Program
    {
        static void Main(string[] args)
        {
            List<int> daysToSolve = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12];
            var individualDayTypes = Assembly.GetExecutingAssembly()
                .GetTypes()
                .Where(t =>  t.IsSubclassOf(typeof(Solution)))
                .OrderBy(t => ((Solution)Activator.CreateInstance(t)!).Day);


            foreach (var dayType in individualDayTypes)
            {
                var dayInstance = (Solution)Activator.CreateInstance(dayType)!;
                if (daysToSolve.Contains(dayInstance.Day))
                {
                    Console.WriteLine($"=== DAY {dayInstance.Day} ===");
                    dayInstance.Solve();
                    Console.WriteLine();
                }

                else
                {
                    Console.WriteLine($"=== SKIPPING DAY {dayInstance.Day} ===");
                }
            }
        }
    }
}