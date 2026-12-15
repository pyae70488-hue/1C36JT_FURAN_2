namespace 復習問題1_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int data, iValue, work;
            data = 3;
            iValue = 10;
            Console.WriteLine($"data:{data}");
            Console.WriteLine($"iValue:{iValue}");
            work = iValue;
            iValue = data;
            data = work;
            Console.WriteLine($"data:{data}");
            Console.WriteLine($"iValue:{iValue}");
        }
    }
}
