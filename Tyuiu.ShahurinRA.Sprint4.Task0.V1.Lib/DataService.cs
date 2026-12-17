using tyuiu.cources.programming.interfaces.Sprint4;
namespace Tyuiu.ShahurinRA.Sprint4.Task0.V1.Lib;
public class DataService : ISprint4Task0V1
{
    public int GetSumEvenArrEl(int[] array)
    {
        return array.Where(value => value % 2 == 0).Sum();
    }
}
