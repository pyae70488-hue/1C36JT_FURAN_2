namespace extra_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your coin flip number N:");
            int N = int.Parse(Console.ReadLine());
            Random rnd = new Random();
            Console.WriteLine(rnd);
        }
    }
}
