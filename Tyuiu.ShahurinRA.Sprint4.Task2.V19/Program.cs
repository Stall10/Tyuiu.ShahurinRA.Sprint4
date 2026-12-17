using Tyuiu.ShahurinRA.Sprint4.Task2.V19.Lib;
namespace Tyuiu.ShahurinRA.Sprint4.Task2.V19;
internal class Program
{
    private static void Main()
    {
        Console.Title = "Спринт #4 | Выполнил: Шахурин Р. А. | ИБКСб-26-1";
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* Спринт #4 | Задание 2 | Вариант 19".PadRight(74) + "*");
        Console.WriteLine("* Выполнил: Шахурин Роман Алексеевич | ИБКСб-26-1                         *");
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("Сумма нечётных элементов случайного массива");
        var random = new Random(19); int[] array = Enumerable.Range(0, 14).Select(_ => random.Next(4, 10)).ToArray();
        Console.WriteLine("Массив: " + string.Join(", ", array));
        Console.WriteLine("РЕЗУЛЬТАТ: " + new DataService().Calculate(array));
    }
}
