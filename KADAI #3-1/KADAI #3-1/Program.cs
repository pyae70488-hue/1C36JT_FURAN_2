namespace KADAI__3_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("10の倍数を入れてください");
            string s = Console.ReadLine();
            int Number = int.Parse(s);
            Console.WriteLine(Number + "は");
            if (Number % 10 == 0)
                Console.WriteLine("10の倍数です。");
            else
                Console.WriteLine("10の倍数じゃありません。");

        }
    }
}
