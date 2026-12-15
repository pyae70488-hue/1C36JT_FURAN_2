using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Enshu8_1
{
    public class StubYearService : IYearSeivice
    {
        public string GetYearInfo(string yearStr)
        {
            return "うるう年";
        }
    }
}
