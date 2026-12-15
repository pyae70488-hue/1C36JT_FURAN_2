
using Enshu6_1_1C36JT;
using Xunit;

namespace GetSum1
{
    public class FactTest
    {
        [Fact]
        public void FirstNumberInvalid()
        {
            SumChecker checker = new SumChecker();
            string result = checker.CheckSum("abc", "3");

            Assert.Equal(
                "The First Number is invalid. Please enter valid integers.",
                result);
        }

        [Fact]
        public void SecondNumberInvalid()
        {
            SumChecker checker = new SumChecker();
            string result = checker.CheckSum("10", "abc");

            Assert.Equal(
                "The Second Number is invalid. Please enter valid integers.",
                result);
        }

        [Fact]
        public void FirstNumberEmpty()
        {
            SumChecker checker = new SumChecker();
            string result = checker.CheckSum("", "20");

            Assert.Equal(
                "The First Number is invalid. Please enter valid integers.",
                result);
        }

        [Fact]
        public void SecondNumberEmpty()
        {
            SumChecker checker = new SumChecker();
            string result = checker.CheckSum("10", "");

            Assert.Equal(
                "The Second Number is invalid. Please enter valid integers.",
                result);
        }

        [Fact]
        public void ValidNumbers()
        {
            SumChecker checker = new SumChecker();
            string result = checker.CheckSum("10", "20");

            Assert.Equal("30", result);
        }
    }
}
