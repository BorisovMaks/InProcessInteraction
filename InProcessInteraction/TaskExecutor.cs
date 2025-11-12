namespace InProcessInteraction
{
    public class TaskExecutor : IExecutor
    {
        // Параллельное вычисление суммы элементов массива с использованием задач (System.Threading.Tasks.Task)
        public long CalculateSum(int[] array)
        {
            int taskCount = Environment.ProcessorCount;
            long chunkSize = array.Length / taskCount;
            var tasks = new Task<long>[taskCount];

            for (int i = 0; i < taskCount; i++)
            {
                int start = (int)(i * chunkSize);
                int end = (i == taskCount - 1) ? array.Length : (int)((i + 1) * chunkSize);

                tasks[i] = Task.Factory.StartNew((obj) =>
                {
                    var (s, e) = ((int, int))obj!;
                    long sum = 0;

                    for (int j = s; j < e; j++)
                    {
                        sum += array[j];
                    }

                    return sum;

                }, (start, end));                               
            }

            Task.WaitAll(tasks);

            return tasks.Sum(t => t.Result);
        }
    }
}