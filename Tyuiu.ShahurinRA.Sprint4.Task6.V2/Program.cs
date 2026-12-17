using Tyuiu.ShahurinRA.Sprint4.Task6.V2.Lib;
namespace Tyuiu.ShahurinRA.Sprint4.Task6.V2;
internal class Program
{
    private static void Main()
    {
        Console.Title = "Спринт #4 | Выполнил: Шахурин Р. А. | ИБКСб-26-1";
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* Спринт #4 | Задание 6 | Вариант 2".PadRight(74) + "*");
        Console.WriteLine("* Выполнил: Шахурин Роман Алексеевич | ИБКСб-26-1                         *");
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("Элементы массива длиной больше 5 символов");
        string[] array = { "Белый", "Черный", "Зеленый", "Синий", "Красный", "Желтый", "Фиолетовый" };
        Console.WriteLine("Результат: " + string.Join(", ", new DataService().Calculate(array)));
    }
}
