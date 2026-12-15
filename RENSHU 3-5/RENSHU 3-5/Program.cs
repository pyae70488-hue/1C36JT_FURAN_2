namespace RENSHU_3_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Please,Enter your mark from the PROGRAMMING exam=");
            string s = Console.ReadLine();
            int MARK = int.Parse(s);
            Console.WriteLine("Your Marks=" + MARK );
            if (80 >= MARK && MARK >= 0)
                Console.WriteLine("Let's do it");
            if (80 <= MARK && MARK <= 99)
                Console.WriteLine("Just do it");
            if (MARK == 100)
                Console.WriteLine("満点です。");
            Console.WriteLine("Please Enter Your Number");
            Console.WriteLine("Your number is 99.");
            string a = Console.ReadLine();
            int Number = int.Parse(a);
            Console.WriteLine("Your Numberis" + "Number" + '.');
            if (Number == 99)
                Console.WriteLine("プログラミンは好きになちゃっいました");
            else
                Console.WriteLine("ERROR");
        }
    }
}
