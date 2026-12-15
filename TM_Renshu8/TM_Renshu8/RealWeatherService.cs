using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TM_Renshu8
{
    internal class RealWeatherService : IWeatherService
    {
        public String GetTodayWeather()
        {
            return "Sunny";
        }
    }
}
