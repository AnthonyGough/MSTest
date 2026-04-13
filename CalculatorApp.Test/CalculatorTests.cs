namespace CalculatorApp.Test;

[TestClass]
public class CalculatorTests
{
    const int POSITIVE_VALUE_ONE = 13;
    const int POSITIVE_VALUE_TWO = 5;
    const int POSITIVE_SUM = 18;

    Calculator? calculator;

    [TestInitialize]
    public void TestInitialize()
    {
        calculator = new Calculator();
    }

    [TestMethod]
    public void Add_TwoPositiveNumbers_PositiveNumber()
    {
        int actualSum = calculator.Add(POSITIVE_VALUE_ONE, POSITIVE_VALUE_TWO);
        Assert.AreEqual(POSITIVE_SUM, actualSum);
    }

    [TestMethod]
    public void Add_PostiveNumberToZero_SameNumber()
    {
        int actualSum = calculator.Add(POSITIVE_VALUE_ONE, 0);
        Assert.AreEqual(POSITIVE_VALUE_ONE, actualSum);
    }

    [TestMethod]
    [ExpectedException(typeof(OverflowException))]
    public void Add_IntMaxValuePlusOne_OverflowEx()
    {
        calculator.Add(int.MaxValue,1);
    }

    [TestMethod] 
    [ExpectedException(typeof(DivideByZeroException))]
    public void Divide_PositiveValueDivideByZero()
    {
        calculator.Divide(POSITIVE_VALUE_ONE, 0);
    }

    [TestMethod]
    [ExpectedException(typeof(OverflowException))]
    public void Multiply_TwoLargeNumber_OverflowEx()
    {
        calculator.Multiply(38247328, 23872834);
    }
}
