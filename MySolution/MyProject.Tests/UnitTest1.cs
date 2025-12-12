using Xunit;
using MathOperations.Operations;

namespace MathOperations.Tests
{
    public class PowerTests
    {
        [Theory]
        [InlineData(2, 3, 8)]
        [InlineData(5, 2, 25)]
        [InlineData(3, 4, 81)]
        public void RaiseToPower_PositiveExponent_ReturnsCorrectValue(double baseNum, double exponent, double expected)
        {
            double result = Power.RaiseToPower(baseNum, exponent);
            Assert.Equal(expected, result, 5);
        }

        [Fact]
        public void RaiseToPower_ZeroExponent_ReturnsOne()
        {
            double result = Power.RaiseToPower(5, 0);
            Assert.Equal(1, result, 5);
        }

        [Fact]
        public void RaiseToPower_NegativeExponent_ReturnsReciprocal()
        {
            double result = Power.RaiseToPower(2, -2);
            Assert.Equal(0.25, result, 5);
        }

        [Fact]
        public void RaiseToPower_FractionalExponent_ReturnsRoot()
        {
            double result = Power.RaiseToPower(16, 0.5);
            Assert.Equal(4, result, 5);
        }
    }
}