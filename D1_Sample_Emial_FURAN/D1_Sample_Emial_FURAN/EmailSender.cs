using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace D1_Sample_Emial_FURAN
{
    internal class EmailSender:Isend
    {
        public void Send(string message)
    {
        Console.WriteLine($"Sending email with message: {message}");
    }
}
}
