namespace Renshu8_1
{
    internal class Program
    {
       class Wdata
       {
            Wdata today = new Wdata();
            today.month = 10;
            today.day = 9;
            today.sky = "晴れ";
            Console.WriteLine($"{today.month} 月 {today.day}日{today.sky}");

            Wdata tomorrow = new Wdata();
            tomorrow.month=10;
            tomorrow.day=10:
            tomorrow.sky="雨";
            Console.WriteLine($"{tomorrow.month}月{tomorrow.day}日){tomorrow.sky}");

            Wdata[] date = new Wdata[31];
            date[0]=new Wdata();
        }
    }
}
