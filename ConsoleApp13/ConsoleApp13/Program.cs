namespace ConsoleApp13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var input = Console.ReadLine().Split(' ');
            int X = int.Parse(input[0]);
            int Y = int.Parse(input[1]);
            int Z = int.Parse(input[2]);

            int answer = int.MaxValue;

            // X を優先して使う場合
            for (int xCount = Z / X; xCount >= 0; xCount--)
            {
                int remain = Z - xCount * X;
                int yCount = remain / Y;
                int oneCount = remain - yCount * Y;
                int total = xCount + yCount + oneCount;
                if (total < answer) answer = total;
            }

            // Y を優先して使う場合
            for (int yCount = Z / Y; yCount >= 0; yCount--)
            {
                int remain = Z - yCount * Y;
                int xCount = remain / X;
                int oneCount = remain - xCount * X;
                int total = xCount + yCount + oneCount;
                if (total < answer) answer = total;
            }

            Console.WriteLine(answer);
        }
    
    }
}
