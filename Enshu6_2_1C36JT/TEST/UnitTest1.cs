using Enshu6_2_1C36JT;
using System;
using Xunit;
namespace TEST  
{
    public class UnitTest1
    {
        [Theory]
        [InlineData("abc", "成績:不正な値")]
        [InlineData("", "成績:不正な値")]
        [InlineData("101", "成績:不正な値")]
        [InlineData("-1", "成績:不正な値")]
        [InlineData("100", "成績:S")]
        [InlineData("90", "成績:S")]
        [InlineData("89", "成績:A")]
        [InlineData("80", "成績:A")]
        [InlineData("79", "成績:B")]

        public void TestCheckGrade(string input, string expected)
        {
           GradeChecker gradeChecker = new GradeChecker();
            string result = gradeChecker.GradeChacker(input);
            Assert.Equal(expected, result);
        }
    }
}
