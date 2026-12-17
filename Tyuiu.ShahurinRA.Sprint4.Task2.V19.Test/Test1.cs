using Tyuiu.ShahurinRA.Sprint4.Task2.V19.Lib;
namespace Tyuiu.ShahurinRA.Sprint4.Task2.V19.Test;
[TestClass]
public sealed class Test1
{
    [TestMethod]
    public void Calculation_ReturnsExpectedResult()
    {
        int[] array = { 4, 5, 6, 7, 8, 9, 5, 7, 4, 6, 9, 8, 5, 7 };
        Assert.AreEqual(54, new DataService().Calculate(array));
    }
}
