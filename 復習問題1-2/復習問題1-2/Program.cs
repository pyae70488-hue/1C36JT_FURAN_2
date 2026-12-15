namespace 復習問題1_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int shincho, taiju;
            shincho = 170;
            taiju = 55;
            double BMI = taiju / ((shincho / 100.0) * (shincho / 100.0));
            Console.WriteLine(BMI);
        }
    }
}
