namespace ConsoleApp9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int input = int.Parse(Console.ReadLine());
            for (int i = 1; i < input; i++)
            { 
                if(i%3==0)
                {
                    string i = "Buzz";
                    Console.Write(i);
                }
                if(i%5==0)
                {
                    Console.Write("Fuzz");
                }
                Console.WriteLine(i);
            }
        }
    }
}
