namespace InProcessInteraction
{
    public class ParallelExecutor : IExecutor
    {
        // Параллельное вычисление суммы элементов массива с использованием библиотеки Parallel
        public long CalculateSum(int[] array)
        {
            long totalSum = 0;

            Parallel.For
            (
                0,
                array.Length, 
                () => 0L,
                (i, loopState, localSum) => localSum + array[i],
                localSum => Interlocked.Add(ref totalSum, localSum)
            );

            return totalSum;
        }
    }
}
