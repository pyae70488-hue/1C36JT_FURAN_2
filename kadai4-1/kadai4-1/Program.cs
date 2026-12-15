namespace kadai4_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("nの値＝");
            int n = int.Parse(Console.ReadLine());
            int i, J;
            for (i = 0; i < n; i++)
            {
                for (J = 0; J < n; J++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
        }
    }
}
