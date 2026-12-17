using tyuiu.cources.programming.interfaces.Sprint4;
namespace Tyuiu.ShahurinRA.Sprint4.Task4.V28.Lib;
public class DataService : ISprint4Task4V28
{
    public int[,] Calculate(int[,] array)
    {
        int[,] result = (int[,])array.Clone(); for (int row = 0; row < result.GetLength(0); row++) for (int col = 0; col < result.GetLength(1); col++) if (result[row, col] % 2 == 0) result[row, col] = 1; return result;
    }
}
