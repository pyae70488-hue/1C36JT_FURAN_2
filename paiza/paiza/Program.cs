namespace paiza
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int mark = int.Parse(Console.ReadLine());
            int num=int.Parse(Console.ReadLine());
            int total = mark + num;
            if (total >= 50)
                Console.WriteLine("YES");
            else
                Console.WriteLine("no");

        }
    
    }
}
