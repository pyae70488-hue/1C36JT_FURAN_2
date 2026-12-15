using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace D1_Sample_Emial_FURAN
{
    internal class Linesender : Isend
    { public void Send(string message)
        {
            Console.WriteLine($"Sending line message with message: {message}");
        }
    }
}
