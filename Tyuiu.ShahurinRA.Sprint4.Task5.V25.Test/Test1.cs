using Tyuiu.ShahurinRA.Sprint4.Task5.V25.Lib;
namespace Tyuiu.ShahurinRA.Sprint4.Task5.V25.Test;
[TestClass]
public sealed class Test1
{
    [TestMethod]
    public void Calculation_ReturnsExpectedResult()
    {
        int[,] array = { {-4,1,0,3,-2}, {2,-1,-3,1,0}, {-4,3,2,-2,-1}, {0,1,-1,3,-4}, {2,-3,0,-2,1} };
        Assert.AreEqual(19, new DataService().Calculate(array));
    }
}
