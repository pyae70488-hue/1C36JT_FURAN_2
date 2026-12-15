using TM_Renshu4;

namespace TM_Renshu4_Test
{
    public class CalcFareTest
    {
        [Theory]
        [InlineData("A01", "B17")]
        [InlineData("B01", "A17")]
        [InlineData("B001", "B17")]
        [InlineData("A01", "B017")]
        public void WrongStation(string on,string off)
        {
            CalcFare target = new CalcFare();
            Assert.Throws<ArgumentException>(() => target.GetFare(on,off, false));
        }

        [Theory]
        [InlineData("A01", "A05", false, 240)]
        [InlineData("A01", "A09", false, 300)]
        [InlineData("A01", "A13", false, 360)]
        [InlineData("A01", "A16", false, 430)]
        [InlineData("A01", "A17", false, 490)]
        [InlineData("A01", "A17", true, 250)]
        [InlineData("A03", "A01", false, 180)]
        [InlineData("A01", "A03", true, 90)]
        public void GetFareTest(string on, string off, bool isChild, int expected)
        {
            CalcFare target = new CalcFare();
            Assert.Equal(expected, target.GetFare(on, off, isChild));
        }
    }
}