
using Enshu6_1_1C36JT;
using Xunit;

namespace GetSum1
{
    public class TheoryTest
    {
        [Theory]
        [InlineData("abc", "3", "The First Number is invalid. Please enter valid integers.")]
        [InlineData("10", "abc", "The Second Number is invalid. Please enter valid integers.")]
        [InlineData("", "20", "The First Number is invalid. Please enter valid integers.")]
        [InlineData("10", "", "The Second Number is invalid. Please enter valid integers.")]
        [InlineData("10", "20", "30")]
        public void SumChecker(
            string num1,
            string num2,
            string expectedOutput)
        {
            SumChecker checker = new SumChecker();

            string result = checker.CheckSum(num1, num2);

            Assert.Equal(expectedOutput, result);
        }
    }
}
