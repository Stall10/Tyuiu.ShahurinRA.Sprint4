using Tyuiu.ShahurinRA.Sprint4.Task4.V28.Lib;
namespace Tyuiu.ShahurinRA.Sprint4.Task4.V28.Test;
[TestClass]
public sealed class Test1
{
    [TestMethod]
    public void Calculation_ReturnsExpectedResult()
    {
        int[,] array = { {3,3,1,1,4}, {2,4,2,1,5}, {2,2,2,2,2}, {1,5,4,5,4}, {1,2,3,2,4} };
        Assert.IsTrue(new DataService().Calculate(array).Cast<int>().SequenceEqual(new int[,] { {3,3,1,1,1}, {1,1,1,1,5}, {1,1,1,1,1}, {1,5,1,5,1}, {1,1,3,1,1} }.Cast<int>()));
    }
}
