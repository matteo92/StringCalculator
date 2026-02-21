using System;
using Xunit;
using StringCalculator.Domain;
using System.Linq;

namespace StringCalculator.Tests
{
    public class StringCalculatorTests
    {
        private readonly IStringCalculator _calculator;
        private readonly IReasoningLogger _logger;

        public StringCalculatorTests()
        {
            _logger = new ReasoningLogger();
            var parser = new InputParser(_logger);
            _calculator = new Domain.StringCalculator(_logger, parser);
        }

        [Fact]
        public void Add_EmptyString_ReturnsZero()
        {
            Assert.Equal(0, _calculator.Add(""));
        }

        [Theory]
        [InlineData("1", 1)]
        [InlineData("2", 2)]
        public void Add_SingleNumber_ReturnsNumber(string input, int expected)
        {
            Assert.Equal(expected, _calculator.Add(input));
        }

        [Theory]
        [InlineData("1,2", 3)]
        [InlineData("10,20", 30)]
        public void Add_TwoNumbers_ReturnsSum(string input, int expected)
        {
            Assert.Equal(expected, _calculator.Add(input));
        }

        [Theory]
        [InlineData("1,2,3,4,5", 15)]
        [InlineData("10,20,30,40", 100)]
        public void Add_MultipleNumbers_ReturnsSum(string input, int expected)
        {
            Assert.Equal(expected, _calculator.Add(input));
        }

        [Fact]
        public void Add_NewLinesAsDelimiters_ReturnsSum()
        {
            Assert.Equal(6, _calculator.Add("1\n2,3"));
        }

        [Fact]
        public void Add_NegativeNumbers_ThrowsException()
        {
            var ex = Assert.Throws<ArgumentException>(() => _calculator.Add("1,-2,3,-4"));
            Assert.Contains("negativi non ammessi", ex.Message);
            Assert.Contains("-2", ex.Message);
            Assert.Contains("-4", ex.Message);
        }

        [Fact]
        public void Add_NumbersGreaterThanOrEqualTo1000_AreIgnored()
        {
            Assert.Equal(2, _calculator.Add("1000,2"));
            Assert.Equal(2, _calculator.Add("1001,2"));
        }

        [Fact]
        public void Add_UserInputComplexString_ReturnsExpectedSum()
        {
            // Input: ",1,2,1111111111,0000000001@1a115.8"
            // Numbers extracted: 1, 2, 1111111111 (ignored), 0,0,0,0,0,0,0,0,0, 1, 1, 115, 8
            // Sum: 1 + 2 + 0 + 1 + 1 + 115 + 8 = 128
            Assert.Equal(128, _calculator.Add(",1,2,1111111111,0000000001@1a115.8"));
        }

        [Theory]
        [InlineData("//[***]//1***2***3", 6)]
        [InlineData("//[*][%]//1*2%3", 6)]
        [InlineData("//[delim1][delim2]//1delim12delim23", 6)]
        public void Add_CustomDelimiters_ReturnsSum(string input, int expected)
        {
            Assert.Equal(expected, _calculator.Add(input));
        }

        [Fact]
        public void Add_StandardKataFormat_CustomDelimiter_ReturnsSum()
        {
            Assert.Equal(3, _calculator.Add("//;\n1;2"));
        }
    }
}
