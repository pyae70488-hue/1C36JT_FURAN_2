namespace lgo_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double A;
            int B;
            A = 3.14;
            B = (int)A;
            A = B * 3;
            Console.WriteLine("A" + A.ToString());
            Console.WriteLine("B" + B.ToString());
        }
    }
}
