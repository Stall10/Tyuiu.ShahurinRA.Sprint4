using Tyuiu.ShahurinRA.Sprint4.Task7.V14.Lib;
namespace Tyuiu.ShahurinRA.Sprint4.Task7.V14;
internal class Program
{
    private static void Main()
    {
        Console.Title = "Спринт #4 | Выполнил: Шахурин Р. А. | ИБКСб-26-1";
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* Спринт #4 | Задание 7 | Вариант 14".PadRight(74) + "*");
        Console.WriteLine("* Выполнил: Шахурин Роман Алексеевич | ИБКСб-26-1                         *");
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("Сумма нечётных цифр матрицы 3 на 4");
        const string digits = "458712659137"; int rows = 3, columns = 4;
        int[,] matrix = new int[rows, columns];
        for (int i = 0; i < digits.Length; i++) matrix[i / columns, i % columns] = digits[i] - 48;
        for (int r = 0; r < rows; r++) Console.WriteLine(string.Join(" ", Enumerable.Range(0, columns).Select(c => matrix[r, c])));
        Console.WriteLine("Сумма нечётных цифр: " + new DataService().Calculate(rows, columns, digits));
    }
}
