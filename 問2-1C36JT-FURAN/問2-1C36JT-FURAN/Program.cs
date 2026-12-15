namespace 問2_1C36JT_FURAN
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] score = { 12, 24, 30, 42, 48, 53, 62, 78, 88, 94 };

            Console.Write("検索する値を入力：");
            string atai = Console.ReadLine();
            int x = int.Parse(atai);
            int cnt = BinarySearch(x, score);
            if (cnt > 0)
            {
                Console.WriteLine("入力した値が見つかりました");
            }
            else
            {
                Console.WriteLine("入力した値が見つかりません");
            }
            Console.WriteLine("検索した回数は" + Math.Abs(cnt) + "回です");
            int BinarySearch(int x, int[] score)
            {
                cnt = 0;
                int L = 0;
                int H = score.Length - 1;
                int M = (L + H) / 2;
                while (L <= H)
                {
                    cnt++;
                    if (x == score[M])
                    {
                        return cnt;
                    }
                    else if (x < score[M])
                    {
                        H = M - 1;
                    }
                    else
                    {
                        L = M + 1;
                    }
                    M = (L + H) / 2;
                }
                return cnt * -1;
            }
        }
    }
}
