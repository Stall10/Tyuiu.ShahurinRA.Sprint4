using Tyuiu.ShahurinRA.Sprint4.Task1.V14.Lib;
namespace Tyuiu.ShahurinRA.Sprint4.Task1.V14.Test;
[TestClass]
public sealed class Test1
{
    [TestMethod]
    public void Calculation_ReturnsExpectedResult()
    {
        int[] array = { 1, 5, 3, 6, 5, 4, 8, 6, 8, 4, 2, 3, 1 };
        Assert.AreEqual(18, new DataService().Calculate(array));
    }
}
