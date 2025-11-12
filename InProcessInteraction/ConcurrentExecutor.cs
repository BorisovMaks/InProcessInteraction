using System.Collections.Concurrent;

namespace InProcessInteraction
{
    // Параллельное вычисление суммы элементов массива с ConcurrentBag
    public class ConcurrentExecutor : IExecutor
    {
        public long CalculateSum(int[] array)
        {
            var data = new ConcurrentBag<long>();

            Parallel.For(0, array.Length, i =>
            {
                data.Add(array[i]);
            });

            return data.Sum();
        }
    }
}
