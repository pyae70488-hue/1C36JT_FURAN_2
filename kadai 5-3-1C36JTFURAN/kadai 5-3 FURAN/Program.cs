namespace kadai_5_3_FURAN
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your nuber N:");
            int N = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter your number M:");
            int M = int.Parse(Console.ReadLine());
            if (N > 30 || M > 30 || N < 0 || M < 0)
                Console.WriteLine("M and N are between 0 to 30");
            int[] F = new int[31];
                F[0] = 1;
            F[1] = 1;
            for (int i = 2; i <= 30; i++)
            {
                F[i] = F[i - 1] + F[i - 2];
            }
            Console.WriteLine(F[N] + F[M]);
        }
    }
}
