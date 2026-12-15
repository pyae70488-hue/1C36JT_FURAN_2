namespace pr2_q1_FURAN
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("月を入力してください");
            int month=int.Parse(Console.ReadLine());

            Console.WriteLine("日を入力してください");
            int day=int.Parse(Console.ReadLine());

            Console.WriteLine("地域を入力してください");
            string region = Console.ReadLine();
            Console.WriteLine("気温を入力してください");
            int temperature=int.Parse(Console.ReadLine());
            Console.WriteLine("本日は"+month+"月"+day+"日です");
            Console.WriteLine(region+"の気温は"+temperature+"度です");
        }
    }
}
