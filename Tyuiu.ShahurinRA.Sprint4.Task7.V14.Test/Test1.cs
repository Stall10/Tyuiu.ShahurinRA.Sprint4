using Tyuiu.ShahurinRA.Sprint4.Task7.V14.Lib;
namespace Tyuiu.ShahurinRA.Sprint4.Task7.V14.Test;
[TestClass]
public sealed class Test1
{
    [TestMethod]
    public void Calculation_ReturnsExpectedResult()
    {
        const string digits = "458712659137"; int rows = 3, columns = 4;
        Assert.AreEqual(38, new DataService().Calculate(3, 4, digits));
    }
}
