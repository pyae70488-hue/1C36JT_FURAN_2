
namespace Enshu6_1_1C36JT
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the First Number:");
            string num1 = Console.ReadLine() ?? "";

            Console.WriteLine("Enter the Second Number:");
            string num2 = Console.ReadLine() ?? "";

            SumChecker checker = new SumChecker();

            string result = checker.CheckSum(num1, num2);

            Console.WriteLine("Result: " + result);
        }
    }
}
