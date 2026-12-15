using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
using System.Threading.Tasks;

namespace renshuu8_2
{
    internal class boss
    {
        public int add(int x, int y)
        {
            int r;
            r = x - y;
            return r;
        }
        public void disp(int a)
        {
            Console.WriteLine(a);
            return;
        }
    }
}
