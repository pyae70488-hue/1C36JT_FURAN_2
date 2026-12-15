using System.ComponentModel.Design;
using System.Globalization;

namespace kadai4_11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("put your number");
            int n = int.Parse(Console.ReadLine());
            for (int i = 0; i < n; i++)
            {
                {
                    for (int j = 0; j < n; j++)
                    {
                        if ((i+j)%2==0)
                        {
                            Console.Write(" ■　");
                        }
                        else
                        {
                            Console.Write(" □　");
                        }
                    }
                }
              
                Console.WriteLine();
            }
      
        }
    }　
}
