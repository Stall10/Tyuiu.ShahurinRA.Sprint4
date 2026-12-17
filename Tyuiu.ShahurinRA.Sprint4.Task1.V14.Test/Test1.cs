using Tyuiu.ShahurinRA.Sprint4.Task1.V14.Lib;
namespace Tyuiu.ShahurinRA.Sprint4.Task1.V14.Test;
[TestClass]
public sealed class Test1
{
    [TestMethod]
    public void Calculation_ReturnsExpectedResult()
    {
        Console.WriteLine("Введите 13 целых чисел (1..8), разделённых пробелами или запятыми:"); int[] array = ReadValues(13);
        Assert.AreEqual(18, new DataService().Calculate(array));
    }
}
