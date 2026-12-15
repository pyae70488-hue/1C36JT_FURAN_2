namespace 問2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int Cnt;
            int[] Array1 = { 1, 2, 3, 4, 5, 6, 7 };
            int[] Array2 = { 0, 0, 0, 0, 0, 0, 0 };
            Console.Write("実行前のArray 1 の内容：");
           for (Cnt=0; Cnt<Array1.Length; Cnt++) 
            {
                Console.Write(Array1[Cnt]);
            }
            Console.WriteLine();
           Console.Write("実行前のArray 2 の内容:");
           for(Cnt=0; Cnt<Array2.Length; Cnt++)
            {
                Console.Write(Array2[Cnt]);
            }
           Console.WriteLine();
            for(Cnt=0;Cnt<=6;Cnt++)
            {
                Array2[Array1.Length-Cnt-1]=Array1[Cnt]; 
            }
            Console.Write("実行前のArray 1 の内容：");
            for (Cnt = 0; Cnt < Array1.Length; Cnt++)
            {
                Console.Write(Array1[Cnt]);
            }
            Console.WriteLine();
            Console.Write("実行前のArray 2 の内容:");
            for (Cnt = 0; Cnt < Array2.Length; Cnt++)
            {
                Console.Write(Array2[Cnt]);
            }
            Console.WriteLine();
        }
    }
}
