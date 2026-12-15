using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Renshu8_1
{
     internal class Program
    {
       static void Main(string[] args)
        {
            Wdata today=new Wdata();
            today.month = 10;
            today.day = 9;
            today.sky = "晴れ";
            Console.WriteLine($"{today.month} 月 {today.day}日{today.sky}");
        }
    }
   
}
