using System.Security.Cryptography.X509Certificates;

namespace CalculatorApp.Test;

[TestClass]
public class CalculatorTests
{
    const int POSITIVE_VALUE_ONE = 9;
    const int POSITIVE_VALUE_TWO = 6;
    const int POSITIVE_VALUE_SUM_OUTCOME = 15;

    Calculator? calculator;

    [TestInitialize]
    public void Setup()
    {
        calculator = new Calculator();
    }
    [TestMethod]
    public void Add_TwoPositiveNumbers_PositiveNumber()
    {
        int actualSum = calculator.Add(POSITIVE_VALUE_ONE, POSITIVE_VALUE_TWO);
        Assert.AreEqual(POSITIVE_VALUE_SUM_OUTCOME, actualSum);
    }
    [TestMethod]
    public void Add_PositivePlusZero_SamePositiveNumber()
    {
        int actualSum = calculator.Add(POSITIVE_VALUE_ONE, 0);
        Assert.AreEqual(POSITIVE_VALUE_ONE, actualSum);
    }

    [TestMethod]
    public void Add_IntMaxValuePlusOne_OverflowException()
    {
        Assert.ThrowsExactly<OverflowException>(() => calculator.Add(int.MaxValue, 1));
    }

    [TestMethod]
    public void Divide_IntMinValueDivideNegOne_OverflowException()
    {
        Assert.ThrowsExactly<OverflowException>(() => calculator.Divide(int.MinValue, -1));
    }

     [TestMethod]
    public void Divide_PositiveNUmberByZero_DivideByZeroException()
    {
        Assert.ThrowsExactly<DivideByZeroException>(() => calculator.Divide(POSITIVE_VALUE_ONE, 0));
    }
   
}
