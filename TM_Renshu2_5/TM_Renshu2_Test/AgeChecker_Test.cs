using TM_Renshu2;

namespace TM_Renshu2_Test
{
    public class AgeChecker_Test
    {
        //[Fact]
        //public void Adult_Test()
        //{
        //    AgeChecker checker = new AgeChecker();
        //    string result = checker.CheckAge("18");
        //   Assert.Equal("���l", result);
        //}
        //[Fact]
        //public void Child_Test()
        //{
        //    AgeChecker checker = new AgeChecker();
        //    string result = checker.CheckAge("17");
        //    Assert.Equal("�����N", result);
        //}

        //�����ɋL�����Ă�������
        [Theory]
        [InlineData("18", "成人です")]
        [InlineData("17", "未成年です")]
        //
        public void CheckAge_Test(string ageStr, string expected)
        {   AgeChecker checker = new AgeChecker();
            string result = checker.CheckAge(ageStr);
            Assert.Equal(expected, result);
        }


        [Fact]//abc����
        public void NonNumeric_FormatException()
        {
            AgeChecker checker = new AgeChecker();
            Assert.Throws<FormatException>(() => checker.CheckAge("abc"));

        } 
        [Fact]//-1����
        public void AgeIsNegative_Test()
        {
            AgeChecker checker = new AgeChecker();
            string result = checker.CheckAge("-1");
            Assert.Equal("未成年です", result);
        }

        [Fact]//null����
        public void ExceptionInputEmptyString_Test()
        {
            AgeChecker checker = new AgeChecker();
            Assert.Throws<FormatException>(() => checker.CheckAge(""));

        }
    }
}