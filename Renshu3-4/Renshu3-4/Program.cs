using System.Transactions;

namespace Renshu3_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Please,Enter Your numbers between 0 to 9999");
            string s = Console.ReadLine();
            int number = int.Parse(s);
            Console.WriteLine(number + "は");
            if (0 <= number && number <= 9)
                Console.WriteLine("1桁の数です。");
            else if (10 <= number && number <= 99)
                Console.WriteLine("2桁の数です。");
            else if (100 <= number && number <= 999)
                Console.WriteLine("3桁の数量です.");
            else
                Console.WriteLine("4桁の数です。");
        }
    }
}