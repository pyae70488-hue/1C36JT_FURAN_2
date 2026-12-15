using System.Numerics;

namespace _1C36JT_ピュフラン_kadai2_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string total = "合計";
            string avrage = "平均";
            int kokugo = 80;
            int sansu = 60;
            int rika = 90;
            int ts = (kokugo + sansu + rika);
            int av = ts / 3;
            string totalscore = total +";"+ ts + "点";
            string avs = avrage + ";"+av + "点";
            Console.WriteLine(totalscore);
            Console.WriteLine(avs);
        }
    }
}