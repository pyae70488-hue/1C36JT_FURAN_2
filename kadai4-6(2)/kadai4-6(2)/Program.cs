namespace kadai4_6_2_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("input your number");
            int n = int.Parse(Console.ReadLine());
            int i = 0, j = 0;
            if (n > 0)
            {
                do
                {
                    j = 0;
                    do
                    {
                        Console.Write("*");
                        j++;
                    }
                    while (j <= i);
                    Console.WriteLine();
                    i++;
                } while (i < n);
            }
        }
    }
}
