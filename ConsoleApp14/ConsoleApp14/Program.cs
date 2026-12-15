namespace ConsoleApp14
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var first = Console.ReadLine().Split(' ');
            int N = int.Parse(first[0]);
            int M = int.Parse(first[1]);

            for (int i = 0; i < M; i++)
            {
                int w = int.Parse(Console.ReadLine());

                // 四捨五入して箱の番号を決める
                int k = (int)Math.Round((double)w / N);

                // 0g の箱はないので最小は N
                if (k == 0) k = 1;

                Console.WriteLine(k * N);
            }
        }
    }
}
