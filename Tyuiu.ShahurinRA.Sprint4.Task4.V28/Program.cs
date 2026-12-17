using Tyuiu.ShahurinRA.Sprint4.Task4.V28.Lib;
namespace Tyuiu.ShahurinRA.Sprint4.Task4.V28;
internal class Program
{
    private static void Main()
    {
        Console.Title = "Спринт #4 | Выполнил: Шахурин Р. А. | ИБКСб-26-1";
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* Спринт #4 | Задание 4 | Вариант 28".PadRight(74) + "*");
        Console.WriteLine("* Выполнил: Шахурин Роман Алексеевич | ИБКСб-26-1                         *");
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("Матрица после замены чётных элементов на 1");
        Console.WriteLine("Введите 25 целых чисел (1..5), разделённых пробелами или запятыми:"); int[] values = ReadValues(25, 1, 5); int[,] array = new int[5, 5]; for (int i = 0; i < values.Length; i++) array[i / 5, i % 5] = values[i];
        for (int r = 0; r < array.GetLength(0); r++) Console.WriteLine(string.Join(" ", Enumerable.Range(0, array.GetLength(1)).Select(c => array[r, c])));
        int[,] result = new DataService().Calculate(array);
        Console.WriteLine("Результат:");
        for (int r = 0; r < result.GetLength(0); r++) Console.WriteLine(string.Join(" ", Enumerable.Range(0, result.GetLength(1)).Select(c => result[r, c])));
    }
    private static int[] ReadValues(int count, int min, int max)
    {
        int[] values = Console.ReadLine()!.Split(new[] { ' ', ',', ';', '\t' }, StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToArray();
        if (values.Length != count) throw new ArgumentException($"Нужно ввести ровно {count} чисел.");
        if (values.Any(value => value < min || value > max)) throw new ArgumentOutOfRangeException(nameof(values), $"Все значения должны быть от {min} до {max}.");
        return values;
    }
}
