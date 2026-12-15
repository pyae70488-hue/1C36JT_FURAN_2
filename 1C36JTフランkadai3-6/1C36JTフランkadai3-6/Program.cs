namespace _1C36JTフランkadai3_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("こんにちは,");
            Console.WriteLine("点数を入力してください。");
            string s = Console.ReadLine();
            int mark = int.Parse(s);
            Console.WriteLine("点数＝" + mark + "点");
            if (mark >= 80)
                Console.WriteLine("優");
            if (70 <= mark && mark <= 79)
                Console.WriteLine("良");
            if (60 <= mark && mark <= 69)
                Console.WriteLine("可");
            if (0 <= mark && mark <= 59)
                Console.WriteLine("不可");
        }
    }
}
