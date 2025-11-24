using Xunit;
using Web.Pages;

namespace CalculatorTests
{
    public class CalculatorTests
    {
        private readonly Calculator _calc = new Calculator();

        [Fact]
        public void Add_ReturnsSum()
        {
            Assert.Equal(5, _calc.Add(2, 3));
        }

        [Fact]
        public void Subtract_ReturnsDifference()
        {
            Assert.Equal(-1, _calc.Subtract(2, 3));
        }

        [Fact]
        public void Multiply_ReturnsProduct()
        {
            Assert.Equal(6, _calc.Multiply(2, 3));
        }

        [Fact]
        public void Divide_Behavior()
        {
            // normal division
            Assert.Equal(2, _calc.Divide(6, 3));
            // divide by zero returns 0 (per implementation)
            Assert.Equal(0, _calc.Divide(5, 0));
        }
        
        [Theory]
        [InlineData(2,3,5)]
        [InlineData(-1,1,0)]
        [InlineData(0,0,0)]
        public void Add_Various(int a, int b, int expected)
        {
            Assert.Equal(expected, _calc.Add(a, b));
        }

        [Theory]
        [InlineData(5,3,2)]
        [InlineData(0,5,-5)]
        public void Subtract_Various(int a, int b, int expected)
        {
            Assert.Equal(expected, _calc.Subtract(a, b));
        }

        [Theory]
        [InlineData(2,3,6)]
        [InlineData(-2,3,-6)]
        [InlineData(0,5,0)]
        public void Multiply_Various(int a, int b, int expected)
        {
            Assert.Equal(expected, _calc.Multiply(a, b));
        }

        [Theory]
        [InlineData(10,2,5)]
        [InlineData(7,2,3)] // integer division
        [InlineData(-6,3,-2)]
        public void Divide_Various(int a, int b, int expected)
        {
            Assert.Equal(expected, _calc.Divide(a, b));
        }
    }
}
