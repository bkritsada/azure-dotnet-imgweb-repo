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
    }
}
