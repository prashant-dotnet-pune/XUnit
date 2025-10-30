using Xunit;
using ArithmeticLib;

namespace ArithmeticLib.Tests
{
    public class ArithmeticLibTests
    {
        private readonly ArithmeticLib _arithmetic;

        public ArithmeticLibTests()
        {
            _arithmetic = new ArithmeticLib();
        }

        [Fact]
        public void SumOfTwoNumbers_ReturnsCorrectSum()
        {
            int result = _arithmetic.SumOfTwoNumbers(10, 5);
            Assert.Equal(15, result);
        }

        [Fact]
        public void DifferenceOfTwoNumbers_ReturnsCorrectDifference()
        {
            int result = _arithmetic.DifferenceOfTwoNumbers(10, 5);
            Assert.Equal(5, result);
        }

        [Fact]
        public void ProductOfTwoNumbers_ReturnsCorrectProduct()
        {
            int result = _arithmetic.ProductOfTwoNumbers(10, 5);
            Assert.Equal(50, result);
        }

        [Fact]
        public void DivisionOfTwoNumbers_ReturnsCorrectQuotient()
        {
            double result = _arithmetic.DivisionOfTwoNumbers(10, 2);
            Assert.Equal(5, result);
        }

        [Fact]
        public void DivisionOfTwoNumbers_ThrowsException_WhenDividingByZero()
        {
            Assert.Throws<DivideByZeroException>(() => _arithmetic.DivisionOfTwoNumbers(10, 0));
        }
    }
}
