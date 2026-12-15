using System.ComponentModel.Design;

namespace kadai_FURAN
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int number = int.Parse(Console.ReadLine());
            if (number > 0 || number < 2)
            {
                Console.WriteLine("clear");

            }
            else if (number > 2 || number < 9)
            {
                Console.WriteLine("sunny");

            }
            else if (number >= 9 && number <= 10)
            {
                Console.WriteLine("cloudy");

            }
    }
}
