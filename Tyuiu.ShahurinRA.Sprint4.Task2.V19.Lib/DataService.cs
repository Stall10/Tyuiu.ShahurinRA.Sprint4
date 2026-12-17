using tyuiu.cources.programming.interfaces.Sprint4;
namespace Tyuiu.ShahurinRA.Sprint4.Task2.V19.Lib;
public class DataService : ISprint4Task2V19
{
    public int Calculate(int[] array)
    {
        return array.Where(value => value % 2 != 0).Sum();
    }
}
