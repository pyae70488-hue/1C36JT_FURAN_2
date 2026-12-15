using TM_Renshu2;

namespace TM_Renshu2_Test
{
    public class AgeChecker_Test
    {
        [Fact]
        public void Adult_Test()
        {
            AgeCheker checker = new AgeCheker();
            string result = checker.CheckAge("18");
            Assert.Equal("ê¨êl", result);

        }
        [Fact]
        public void Child_Test()
        {
            AgeCheker checker = new AgeCheker();
            string result = checker.CheckAge("17");
            Assert.Equal("ñ¢ê¨îN",result);
        }

        [Fact]
        public void Mainasu_Test()
        {
            AgeCheker checker = new AgeCheker();
            string result = checker.CheckAge("-1");
            Assert.Equal("ñ¢ê¨îN", result);
        }
    }
}