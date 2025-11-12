namespace InProcessInteraction
{
    public class ThreadExecutor : IExecutor
    {
        /// Параллельное вычисление суммы элементов массива с использованием низкоуровневых потоков (System.Threading.Thread)        
        public long CalculateSum(int[] array)
        {
            int cores = Environment.ProcessorCount;
            long chunkSize = array.Length / cores;
            var threads = new List<Thread>(cores);
            long total = 0;
            object lockObj = new object();

            for (int i = 0; i < cores; i++)
            {
                int start = (int)(i * chunkSize);
                int end = (i == cores - 1) ? array.Length : (int)((i + 1) * chunkSize);

                Thread t = new Thread(() =>
                {
                    long localSum = 0;

                    for (int j = start; j < end; j++)
                    {
                        localSum += array[j];
                    }
                    lock (lockObj)
                    {
                        total += localSum;
                    }
                });

                threads.Add(t);
                t.Start();
            }

            foreach (Thread t in threads)
            {
                t.Join();
            }
            return total;
        }
    }
}
