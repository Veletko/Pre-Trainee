using System.Diagnostics;

namespace PreNet
{
    internal class Program
    {
        static string ProcessData(string dataName)
        {
            Thread.Sleep(2000); 
            return $"Обработка '{dataName}' завершена за 2 секунды";
        }
        static async Task<string> ProcessDataAsync(string dataName)
        {
            await Task.Delay(2000); 
            return $"Обработка '{dataName}' завершена за 2 секунды";
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Синхронная обработка");
            var syncStopwatch = Stopwatch.StartNew();

            string result1 = ProcessData("Файл 1");
            Console.WriteLine(result1);

            string result2 = ProcessData("Файл 2");
            Console.WriteLine(result2);

            string result3 = ProcessData("Файл 3");
            Console.WriteLine(result3);

            Console.WriteLine($"Время синхронной обработки: {syncStopwatch.ElapsedMilliseconds} мс\n");

            Console.WriteLine("Асинхронная обработка");
            var asyncStopwatch = Stopwatch.StartNew();

            Task<string>[] tasks = new Task<string>[]
            {
            ProcessDataAsync("Файл 1"),
            ProcessDataAsync("Файл 2"),
            ProcessDataAsync("Файл 3")
            };


            while (tasks.Length > 0)
            {
                int completedIndex = Task.WaitAny(tasks);
                Console.WriteLine(tasks[completedIndex].Result);
                tasks = tasks.Where((_, index) => index != completedIndex).ToArray();
            }

            Console.WriteLine($"Время асинхронной обработки: {asyncStopwatch.ElapsedMilliseconds} мс");
        }
    }
}
