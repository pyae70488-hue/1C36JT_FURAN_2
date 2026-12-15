namespace ConsoleApp7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("予算を整数で入力してください：");
            int budget = int.Parse(Console.ReadLine());

            Console.Write("参加人数を整数で入力してください：");
            int people = int.Parse(Console.ReadLine());

            bool found = false;

            // マルゲリータの枚数
            for (int m = 0; m <= people; m++)
            {
                // デリシャスミートの枚数
                for (int d = 0; d <= people; d++)
                {
                    // 残りをシーフードにする
                    int s = people - m - d;

                    // マイナスなら無視
                    if (s < 0)
                    {
                        continue;
                    }

                    int total =
                        m * 800 +
                        d * 1100 +
                        s * 1200;

                    // 条件チェック
                    if (total == budget)
                    {
                        Console.WriteLine(
                            $"マルゲリータ{m}枚、" +
                            $"デリシャスミート{d}枚、" +
                            $"シーフードスペシャル{s}枚"
                        );

                        found = true;
                    }
                }
            }

            // 見つからなかった場合
            if (!found)
            {
                Console.WriteLine(
                    "予算を使い切る組み合わせがありませんでした。"
                );
            }
        }
    }
}
    

