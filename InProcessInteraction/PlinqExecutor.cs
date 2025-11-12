namespace InProcessInteraction
{
    public class PlinqExecutor : IExecutor
    {
        // Параллельное вычисление суммы элементов массива с применением Parallel LINQ (PLINQ)
        public long CalculateSum(int[] array)
        {
            return array
                .AsParallel()
                .WithDegreeOfParallelism(Environment.ProcessorCount)
                .Sum(x => (long)x);
        }
    }
}
