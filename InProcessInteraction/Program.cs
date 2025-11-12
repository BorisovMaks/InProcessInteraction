using System.Diagnostics;

namespace InProcessInteraction
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            SystemInfo();

            var executors = new IExecutor[]
            {
                new ThreadExecutor(),
                new TaskExecutor(),
                new ParallelExecutor(),
                new PlinqExecutor(),
                new ConcurrentExecutor(),
            };

            int[] sizesArray = { 100_000, 1_000_000, 10_000_000};           

            foreach (int size in sizesArray)
            {
                int[] testArray = CreateTestArray(size);

                Console.WriteLine($"_________________\n Массив размером {size} элементов");

                var sw = Stopwatch.StartNew();

                long sequentialSum = CalculateSequential(testArray);

                sw.Stop();
                var sequentialTime = sw.ElapsedMilliseconds;
                Console.WriteLine($"Последовательно: {sequentialSum} | Время выполнения {sequentialTime}мс.");

                foreach (var executor in executors)
                {
                    sw.Restart();
                    long parallelSum = executor.CalculateSum(testArray);
                    sw.Stop();

                    var parallelTime = sw.ElapsedMilliseconds;
                    Console.WriteLine($"{executor.GetType().Name} : {parallelSum} | Время выполнения {parallelTime} мс");
                }
            }
        }

        // Окружение (характеристики компьютера и ОС)
        static void SystemInfo()
        {
            Console.WriteLine(" Данные о системе:");
            Console.WriteLine($"Операционная система : {Environment.OSVersion}");
            Console.WriteLine($"Разрядность архитектуры : {(Environment.Is64BitOperatingSystem ? "64-bit" : "32-bit")}");
            Console.WriteLine($"Процессор : {Environment.ProcessorCount} ядер");
            Console.WriteLine($"Рабочий набор памяти текущего процесса: {Environment.WorkingSet / (1024 * 1024)} МБ");
        }

        // Метод заполнения тестового массива случайными значениями
        static int[] CreateTestArray(int size)
        {
            Random random = new Random(14);
            int[] array = new int[size];
            
            for (int i = 0; i < array.Length; i++)
            {
                array[i] = random.Next(1, 100);
            }

            return array;
        }

        /// Последовательное вычисление суммы всех элементов массива
        static long CalculateSequential(int[] array)
        {
            long sum = 0;

            for (int i = 0; i < array.Length; i++)
            {
                sum += array[i];
            }

            return sum;
        }
    }
}
