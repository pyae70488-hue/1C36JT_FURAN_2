namespace pr2_q4_FURAN
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Let's find the AREA.");
            Console.WriteLine("Which shape do you want to calculate the area for?");
            Console.WriteLine("1. Rectangle");
            Console.WriteLine("2. Triangle");
            int choice = Convert.ToInt32(Console.ReadLine());
            if (choice == 1)
            {
                Console.WriteLine("Enter the length of the rectangle:");
                Double length = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine("Enter the width of the rectangle:");
                Double width = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine(length * width + "m² です。");
            }
            else if (choice == 2)
            {
                Console.WriteLine("Enter the base of the triangle:");
                Double baseLength = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine("Enter the height of the triangle:");
                Double height = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine((baseLength * height) / 2 + "m² です。");
            }
        }
    }
}
