using System.Numerics;

namespace kadai4_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("一つ目：");
            int n1 = int.Parse(Console.ReadLine());
            Console.WriteLine("二つ目：");
            int n2 = int.Parse(Console.ReadLine());
            if (n1>=n2)
                
                for (int i = 0; i < n1; i++)
                {
                    for (int j = 0; j < n2; j++)
                    {
                        Console.Write("*");
                    }
                    Console.WriteLine();
                }
            
        }
    }

}
