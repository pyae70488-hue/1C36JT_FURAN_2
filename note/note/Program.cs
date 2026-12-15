namespace note
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] a = new int[5];
            int[] b = new int[5];
            for (int i = 0; i < a.Length; i++)
            {
                a[i] = int.Parse(Console.ReadLine());
            }
            {
                for (int i = 0; i < a.Length; i++)
                {
                    b[i] = a[a.Length - 1 - i];
                }
                for(int i=0;i<b.Length;i++)
                {
                    Console.WriteLine(b[i]);
                }
            }
        }
    }
}