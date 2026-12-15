namespace 復習問題１_５
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int height, weight;
            height = 170;
            weight = 75;
            Console.WriteLine($"BMI={CalcBMI(height, weight)}");
            static double CalcBMI(int height , int weight)
            {
                return weight / ((height / 100.0) * (height / 100.0));
            }
        }
    }
}
