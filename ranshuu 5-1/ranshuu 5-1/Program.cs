namespace ranshuu_5_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("人数を入力してください");
            int n = int.Parse(Console.ReadLine());
            Console.WriteLine($"{n}人の人数を入力せよ");
            int[] scores = new int[n];
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"{i + 1}人目の点数");
                scores[i] = int.Parse(Console.ReadLine());

            }
            int[] distribution = new int[11];
            foreach (int eachScore in scores)
            {
                distribution[eachScore / 10] += 1;
            }
            Console.WriteLine("---分析グラフ---");
            for (int i = 0; i < distribution.Length - 1; i++)
            {
                Console.WriteLine($"{i * 10}~{i * 10 + 9}:");
                for (int j = 0; j < distribution[i]; j++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
            Console.Write("~100:");
            for (int j = 0; j < distribution[10]; j++)
            {
                Console.Write("*");
            }
            Console.WriteLine();
        }
    }
}