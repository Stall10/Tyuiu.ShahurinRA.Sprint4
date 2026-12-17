using Tyuiu.ShahurinRA.Sprint4.Task6.V2.Lib;
namespace Tyuiu.ShahurinRA.Sprint4.Task6.V2.Test;
[TestClass]
public sealed class Test1
{
    [TestMethod]
    public void Calculation_ReturnsExpectedResult()
    {
        string[] array = { "Белый", "Черный", "Зеленый", "Синий", "Красный", "Желтый", "Фиолетовый" };
        CollectionAssert.AreEqual(new string[] { "Черный", "Зеленый", "Красный", "Желтый", "Фиолетовый" }, new DataService().Calculate(array));
    }
}
