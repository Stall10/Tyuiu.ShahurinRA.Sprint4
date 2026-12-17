using tyuiu.cources.programming.interfaces.Sprint4;
namespace Tyuiu.ShahurinRA.Sprint4.Task7.V14.Lib;
public class DataService : ISprint4Task7V14
{
    public int Calculate(int rows, int columns, string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (rows <= 0 || columns <= 0 || value.Length != rows * columns || value.Any(ch => ch < '0' || ch > '9'))
            throw new ArgumentException("Строка должна содержать rows * columns цифр.");
        int[,] matrix = new int[rows, columns];
        for (int i = 0; i < value.Length; i++)
            matrix[i / columns, i % columns] = value[i] - '0';
        int sum = 0;
        foreach (int digit in matrix)
            if (digit % 2 != 0) sum += digit;
        return sum;
    }
}
