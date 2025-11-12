namespace InProcessInteraction
{
    public interface IExecutor
    {
        /// <summary>
        /// Подсчет суммы всех элементов входящих в массив
        /// </summary>
        /// <param name="array">Массив</param>
        /// <returns>Суммарное значение всех элементов массива</returns>
        long CalculateSum(int[] array);
    }
}
