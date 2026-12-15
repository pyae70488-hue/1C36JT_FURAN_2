namespace 問1_1C36JT_FURAN
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] Score = { 30, 48, 42, 78, 62, 12, 88, 53, 94, 24 };

            Console.Write("検索する値を入力：");
            int x = int.Parse(Console.ReadLine());

            int R = LinearSearch(x, Score);


            static int LinearSearch(int x, int[] score)
            {
                int Count = 0;
                for (int Idx = 0; Idx < score.Length; Idx++)
                {
                    Count++;
                    if (score[Idx] == x)
                    {
                        return Count;
                    }
                }
                return -Count;
            }
            if (R > 0)
            {
                Console.WriteLine("入力した値が見つかりました");
            }
            else
            {
                Console.WriteLine("入力した値見つかりません");
            }
            Console.WriteLine("探索した回数は" + Math.Abs(R) + "回です");

        }
    
    }
}
