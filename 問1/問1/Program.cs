namespace 問1
{
    internal class Program
    {
        static void Main(string[] args)
        {
           
            int GTotal = 0;
            int ETotal = 0;
            int OTotal = 0;
            for(int i=1;i<=100;i++)
            {
                GTotal = GTotal + i;
            }
            Console.WriteLine("整数の合計："+GTotal);
            for (int i = 1; i <= 100; i++)
            {
                if (i % 2 == 0)
                {
                    ETotal = ETotal + i;
                }
            }
            Console.WriteLine("偶数の合計:"+ETotal);
            for(int i = 1;i<=100;i++)
            {
                if (i % 2 == 1)
                {
                    OTotal= OTotal + i;
                }
            }
            Console.WriteLine("奇数の合計：" + OTotal);
        }
    }
}
