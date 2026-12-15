namespace kadai_4_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("nの数値：");
            int n = int.Parse(Console.ReadLine());
            int total = 0;
                for(int i=1;i<=n;i++)
            {
                total += i;
            }
            Console.WriteLine("1から" + n + "までのしは" + total + "です。");
        }
    }
}
