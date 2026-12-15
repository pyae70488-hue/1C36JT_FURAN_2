using Enshu8_1;

namespace Enshu8_1_Test
{
    public class RealYearService_Test
    {
        [Fact]
        public void GetYearInfo_Test()
        {
            IYearSeivice Stub= new StubYearService();
            Assert.Equal("うるう年", Stub.GetYearInfo(""));
        }
    }
}
