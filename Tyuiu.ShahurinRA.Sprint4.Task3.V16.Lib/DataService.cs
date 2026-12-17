using tyuiu.cources.programming.interfaces.Sprint4;
namespace Tyuiu.ShahurinRA.Sprint4.Task3.V16.Lib;
public class DataService : ISprint4Task3V16
{
    public int Calculate(int[,] array)
    {
        int min = array[0, array.GetLength(1) - 1]; for (int row = 1; row < array.GetLength(0); row++) min = Math.Min(min, array[row, array.GetLength(1) - 1]); return min;
    }
}
