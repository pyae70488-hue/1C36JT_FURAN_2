namespace renshu3_7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("1目の数値を入力してください");
            string s = Console.ReadLine();
            int n1 = int.Parse(s);
            Console.WriteLine("１目の数値" + "=" + n1);
            Console.WriteLine("２目の数値を入力してください");
            string a = Console.ReadLine();
            int n2 = int.Parse(a);
            Console.WriteLine("２目の数値" + "=" + n2);
            if (n1 >= n2)
                Console.WriteLine(n1 + "は" + n2 + "より大きいです。");
            else
                Console.WriteLine(n2 + "は" + n1 + "より大きいです。");

        }
    }
}
