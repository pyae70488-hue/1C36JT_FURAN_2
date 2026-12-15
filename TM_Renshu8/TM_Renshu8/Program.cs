namespace TM_Renshu8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //IWeatherService weatherService = new RealWeatherService();
            IWeatherService weatherService = new StubWeatherService();
            Console.WriteLine($"Today's weather is {weatherService.GetTodayWeather()}.");
        }
    }
}
