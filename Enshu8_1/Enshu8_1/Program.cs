namespace Enshu8_1
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.Write("西暦を入力：");
            string yearStr = Console.ReadLine();
           // RealYearService service = new RealYearService();
           IYearSeivice service = new StubYearService();
            Console.WriteLine($"結果：{service.GetYearInfo(yearStr)}");
        }
    }
}
