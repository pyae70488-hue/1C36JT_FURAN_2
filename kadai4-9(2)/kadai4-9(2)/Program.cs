namespace kadai4_9_2_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("PUT YOUR NUMBER=");
            int n = int.Parse(Console.ReadLine());

            Console.WriteLine("PUT YOUR SECOND NUMBER=");
            int m = int.Parse(Console.ReadLine());

            Console.WriteLine($"n={n}");
            Console.WriteLine($"m={m}");

            for (int i = 1; i <= n; i++)
            {
                Console.WriteLine(i);

                if (i == m)
                {
                    Console.WriteLine("You are under broke");
                    break;
                }
            }
        }
    }
}
