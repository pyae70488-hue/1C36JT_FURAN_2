using System.ComponentModel.Design;

namespace 復習問題１_３
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("点数を入力してください");
            int score=int.Parse(Console.ReadLine());
            if (score >= 80)
                Console.Write("Excellent");
            else if (score >= 70)
                Console.Write("Good");
            else if (score >= 60)
                Console.Write("Pass");
            else
                Console.Write("Fail");
        }
    }
}
