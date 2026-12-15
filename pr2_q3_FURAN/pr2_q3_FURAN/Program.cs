namespace pr2_q3_FURAN
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] Array = {90, 70, 60, 50, 20, 80, 10, 30, 40};
            for (int i = 0; i < Array.Length; i++)
            {
                if (Array[i] == 90)
                {
                    Console.WriteLine("The Biggest Number is " + Array[i]);
                    Console.WriteLine("The number We Found at " + i + "  times.");
                }
                else if(Array[i] == 10)
                {
                    Console.WriteLine("The Smallest Number is " + Array[i]);
                    Console.WriteLine("The number We Found at " + i + "  times.");
                }
            }
        }
    }
}
