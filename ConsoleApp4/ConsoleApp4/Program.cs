namespace ConsoleApp4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
        {
            static void Main()
            {
                // 入力
                double weight = double.Parse(Console.ReadLine()); // အလေးချိန်
                int area = int.Parse(Console.ReadLine());         // ဒေသ code
                bool isMember = bool.Parse(Console.ReadLine());   // member ဖြစ်/မဖြစ်

                int baseFee = 0;
                int extraFee = 0;

                // 重さによる基本料金
                if (weight <= 0)
                {
                    Console.WriteLine("エラー：重さが不正です");
                    return;
                }
                else if (weight < 5)
                {
                    baseFee = 500;
                }
                else if (weight < 15)
                {
                    baseFee = 1000;
                }
                else if (weight < 25)
                {
                    baseFee = 2000;
                }
                else
                {
                    Console.WriteLine("エラー：重さが大きすぎます");
                    return;
                }

                // 配達地域コードによる追加料金
                if (area == 1)
                {
                    extraFee = 0;
                }
                else if (area == 2)
                {
                    extraFee = 400;
                }
                else if (area == 3)
                {
                    extraFee = 1000;
                }
                else
                {
                    Console.WriteLine("エラー：地域コードが不正です");
                    return;
                }

                // 合計料金
                int total = baseFee + extraFee;

                // 会員割引
                if (isMember && total >= 1500)
                {
                    total = (int)(total * 0.9); // 10%割引 + 小数点切り捨て
                }

                // 出力
                Console.WriteLine(total);
            }
        }
    }
    }
}
