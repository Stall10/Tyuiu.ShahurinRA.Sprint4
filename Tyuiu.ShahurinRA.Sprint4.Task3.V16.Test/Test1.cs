using Tyuiu.ShahurinRA.Sprint4.Task3.V16.Lib;
namespace Tyuiu.ShahurinRA.Sprint4.Task3.V16.Test;
[TestClass]
public sealed class Test1
{
    [TestMethod]
    public void Calculation_ReturnsExpectedResult()
    {
        int[,] array = { { 5, 8, 5, 8, 4 }, { 2, 3, 4, 6, 3 }, { 1, 1, 2, 9, 9 }, { 6, 7, 4, 1, 2 }, { 5, 7, 1, 8, 7 } };
        Assert.AreEqual(2, new DataService().Calculate(array));
    }
}
