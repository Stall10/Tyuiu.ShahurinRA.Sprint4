using tyuiu.cources.programming.interfaces.Sprint4;
namespace Tyuiu.ShahurinRA.Sprint4.Task5.V25.Lib;
public class DataService : ISprint4Task5V25
{
    public int Calculate(int[,] array)
    {
        int sum = 0; foreach (int value in array) if (value > 0) sum += value; return sum;
    }
}
