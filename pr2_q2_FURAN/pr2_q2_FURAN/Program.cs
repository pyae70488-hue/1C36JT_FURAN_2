namespace pr2_q2_FURAN
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("1つ目の整数を入力してください");
            int num1 = int.Parse(Console.ReadLine());
            Console.WriteLine("2つ目の整数を入力してください");
            int num2 = int.Parse(Console.ReadLine());
            if(num1==num2)
            {
                Console.WriteLine("2つの整数は同じです.");
            }
            else　if(num1>num2)
            {
                Console.WriteLine("1つ目の整数の方が大きいです.");
            }
            else if(num1<num2)
            {
                Console.WriteLine("２つ目の整数の方が大きいです.");
            }
           
        }
    }
}
