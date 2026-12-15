namespace 問3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int Year, Month, Day, Cnt;
            int DaysCnt = 0;
            int LeapCnt = 0;
            int WeekNo;
            int[] Days = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
            string[] Week = { "月", "火", "水", "木", "金", "土", "日" };
            Console.WriteLine("年を入力してください.");
            Year = int.Parse(Console.ReadLine());
            Console.WriteLine("Year:" + Year);
            Console.WriteLine("月を入力してください.");
            Month = int.Parse(Console.ReadLine());
            Console.WriteLine("Month:" + Month);
            Console.WriteLine("日を入力してください.");
            Day = int.Parse(Console.ReadLine());
            Console.WriteLine("Day:" + Day);
            for (Cnt = 1980; Cnt <=Year;Cnt++)
            {
                if ((Cnt % 4 == 0 && Cnt % 100 != 0) || (Cnt % 400 == 0)) ;
                {
                    LeapCnt++;
                }
            }
            DaysCnt = (Year - 1980) * 365 + LeapCnt;
            for(Cnt=1;Cnt<=Month-1;Cnt++)
            {
                if(Cnt==2)
                {
                    if ((Year % 400 == 0 && Year % 100 != 0) || (Year % 400 == 0)) ;
                    {
                        DaysCnt++;
                    }
                }
            }
            DaysCnt = DaysCnt + Day;
            WeekNo = DaysCnt % 7;
            Console.WriteLine("指定された日の曜日：" + Week[WeekNo]);
        }   
    }       
}
