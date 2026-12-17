using Tyuiu.ShahurinRA.Sprint4.Task5.V25.Lib;
namespace Tyuiu.ShahurinRA.Sprint4.Task5.V25;
internal class Program
{
    private static void Main()
    {
        Console.Title = "Спринт #4 | Выполнил: Шахурин Р. А. | ИБКСб-26-1";
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* Спринт #4 | Задание 5 | Вариант 25".PadRight(74) + "*");
        Console.WriteLine("* Выполнил: Шахурин Роман Алексеевич | ИБКСб-26-1                         *");
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("Сумма положительных элементов случайной матрицы");
        var random = new Random(25); int[,] array = new int[5, 5]; for (int r = 0; r < 5; r++) for (int c = 0; c < 5; c++) array[r, c] = random.Next(-4, 4);
        for (int r = 0; r < array.GetLength(0); r++) Console.WriteLine(string.Join(" ", Enumerable.Range(0, array.GetLength(1)).Select(c => array[r, c])));
        Console.WriteLine("РЕЗУЛЬТАТ: " + new DataService().Calculate(array));
    }
}
