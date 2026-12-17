using Tyuiu.ShahurinRA.Sprint4.Task0.V1.Lib;
namespace Tyuiu.ShahurinRA.Sprint4.Task0.V1;
internal class Program
{
    private static void Main()
    {
        Console.Title = "Спринт #4 | Выполнил: Шахурин Р. А. | ИБКСб-26-1";
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* Спринт #4 | Задание 0 | Вариант 1".PadRight(74) + "*");
        Console.WriteLine("* Выполнил: Шахурин Роман Алексеевич | ИБКСб-26-1                         *");
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("Сумма чётных элементов массива");
        int[] array = { 6, 4, 3, 2, 1, 0, 9, 8, 7, 5 };
        Console.WriteLine("Массив: " + string.Join(", ", array));
        Console.WriteLine("РЕЗУЛЬТАТ: " + new DataService().GetSumEvenArrEl(array));
    }
}
