using Tyuiu.ShahurinRA.Sprint4.Task1.V14.Lib;
namespace Tyuiu.ShahurinRA.Sprint4.Task1.V14;
internal class Program
{
    private static void Main()
    {
        Console.Title = "Спринт #4 | Выполнил: Шахурин Р. А. | ИБКСб-26-1";
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* Спринт #4 | Задание 1 | Вариант 14".PadRight(74) + "*");
        Console.WriteLine("* Выполнил: Шахурин Роман Алексеевич | ИБКСб-26-1                         *");
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("Сумма нечётных элементов массива");
        Console.WriteLine("Введите 13 целых чисел (1..8), разделённых пробелами или запятыми:"); int[] array = ReadValues(13, 1, 8);
        Console.WriteLine("Массив: " + string.Join(", ", array));
        Console.WriteLine("РЕЗУЛЬТАТ: " + new DataService().Calculate(array));
    }
    private static int[] ReadValues(int count, int min, int max)
    {
        int[] values = Console.ReadLine()!.Split(new[] { ' ', ',', ';', '\t' }, StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToArray();
        if (values.Length != count) throw new ArgumentException($"Нужно ввести ровно {count} чисел.");
        if (values.Any(value => value < min || value > max)) throw new ArgumentOutOfRangeException(nameof(values), $"Все значения должны быть от {min} до {max}.");
        return values;
    }
}
