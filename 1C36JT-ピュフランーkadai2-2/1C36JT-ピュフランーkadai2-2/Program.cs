using System.Runtime.Intrinsics.X86;

namespace _1C36JT_ピュフランーkadai2_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int height = 170;
            int weight = 55;
            int BMI = (weight * 1000) / (height * height);
            Console.WriteLine(BMI);
        }
    }
}
