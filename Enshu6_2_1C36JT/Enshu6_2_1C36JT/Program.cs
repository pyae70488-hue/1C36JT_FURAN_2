namespace Enshu6_2_1C36JT
{
    internal class Program
    {
        static void Main(string[] args)
        {
          Console.WriteLine("Please ente yout marks.");
            int marks = int.Parse(Console.ReadLine());
            if (marks >= 90 && marks <= 100)
            {
                Console.WriteLine("S");
            }
            else if (marks >= 80 && marks <= 89)
            {
                Console.WriteLine("A");
            }
            else if (marks >= 70 && marks<=79)
            {
                Console.WriteLine("B");
            }
            else if (marks >= 60 && marks <= 69)
            {
                Console.WriteLine("C");
            }
            else if (marks>=0 && marks <= 59)
            {
                Console.WriteLine("D");
            }
        }
    }
}
