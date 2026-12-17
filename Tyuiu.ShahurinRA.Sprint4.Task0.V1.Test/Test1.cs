using Tyuiu.ShahurinRA.Sprint4.Task0.V1.Lib;
namespace Tyuiu.ShahurinRA.Sprint4.Task0.V1.Test;
[TestClass]
public sealed class Test1
{
    [TestMethod]
    public void Calculation_ReturnsExpectedResult()
    {
        int[] array = { 6, 4, 3, 2, 1, 0, 9, 8, 7, 5 };
        Assert.AreEqual(20, new DataService().GetSumEvenArrEl(array));
    }
}
