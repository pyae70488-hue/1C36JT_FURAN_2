namespace Renshu3_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Please,Enter your mark.");
            string s = Console.ReadLine();
            int mark = int.Parse(s);
            Console.WriteLine(mark + "is");
            if (0 < mark || mark <100)
                Console.WriteLine("Ok.");
            else
                Console.WriteLine("error.");

        }
    }
}
