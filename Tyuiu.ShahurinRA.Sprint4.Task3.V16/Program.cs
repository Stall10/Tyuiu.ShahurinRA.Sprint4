using Tyuiu.ShahurinRA.Sprint4.Task3.V16.Lib;
namespace Tyuiu.ShahurinRA.Sprint4.Task3.V16;
internal class Program
{
    private static void Main()
    {
        Console.Title = "Спринт #4 | Выполнил: Шахурин Р. А. | ИБКСб-26-1";
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* Спринт #4 | Задание 3 | Вариант 16".PadRight(74) + "*");
        Console.WriteLine("* Выполнил: Шахурин Роман Алексеевич | ИБКСб-26-1                         *");
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("Минимум последнего столбца матрицы");
        int[,] array = { { 5, 8, 5, 8, 4 }, { 2, 3, 4, 6, 3 }, { 1, 1, 2, 9, 9 }, { 6, 7, 4, 1, 2 }, { 5, 7, 1, 8, 7 } };
        Console.WriteLine("РЕЗУЛЬТАТ: " + new DataService().Calculate(array));
    }
}
