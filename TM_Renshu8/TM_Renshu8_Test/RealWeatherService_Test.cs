
using TM_Renshu8;
namespace TM_Renshu8_Test;
    

    public class RealWeatherService_Test
    {
    [Fact]
    public void TGetTodayWeather_Test()
    {
        IWeatherService Stub = new StubWeatherService();
        Assert.Equal("Cloudy", Stub.GetTodayWeather());
    }
    }
    

