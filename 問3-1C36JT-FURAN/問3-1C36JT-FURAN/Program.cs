namespace 問3_1C36JT_FURAN
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] Score = { 30, 48, 42, 78, 62, 12, 88, 53, 94, 24 };
            Console.Write("選択ソート前の配列:");
            WriteArray(Score);
            int cnt = SelectionSort(Score);
            Console.Write("選択ソート後の配列:");
            WriteArray(Score);
            Console.WriteLine("探索回数は" + cnt + "回です");
            Console.Write("検索する値を入力：");
            int x = int.Parse(Console.ReadLine());
            cnt = BinarySearch(x, Score);
            if (cnt > 0)
            {
                Console.WriteLine("入力した値が見つかりました");
            }
            else
            {
                Console.WriteLine("入力した値が見つかりません");
            }
            Console.WriteLine("探索した回数は" + Math.Abs(cnt) + "回です");

            static void WriteArray(int[] Score)
            {
                foreach (int x in Score)
                {
                    Console.Write(x + " ");
                }
                Console.WriteLine();
            }
            static int SelectionSort(int[] Score)

            {

                int cnt = 0;

                for (int head = 0; head < Score.Length - 1; head++)

                {

                    int minIdx = head;

                    for (int idx = head + 1; idx < Score.Length; idx++)

                    {

                        cnt++;

                        if (Score[idx] < Score[minIdx])

                        {

                            minIdx = idx;

                        }

                    }

                    if (head != minIdx)

                    {

                        int work = Score[head];

                        Score[head] = Score[minIdx];

                        Score[minIdx] = work;

                    }

                }

                return cnt;

            }
            static int BinarySearch(int x, int[] Score)

            {

                int left = 0;

                int right = Score.Length - 1;

                int cnt = 0;

                while (left <= right)

                {

                    cnt++;

                    int mid = (left + right) / 2;

                    if (Score[mid] == x)

                        return cnt;

                    if (x < Score[mid])

                        right = mid - 1;

                    else

                        left = mid + 1;

                }

                return -cnt;
            }
        }
    }
}
