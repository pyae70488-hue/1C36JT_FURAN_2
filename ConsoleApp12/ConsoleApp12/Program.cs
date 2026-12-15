namespace ConsoleApp12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n = int.Parse(Console.ReadLine());
            int max = 0;
            for(int i = 0; i < n; i++)
            {
                int a=int.Parse(Console.ReadLine());
                if(a > max)
                {
                    max = a;
                }
            }
            Console.WriteLine(max);
        }
    }
}
