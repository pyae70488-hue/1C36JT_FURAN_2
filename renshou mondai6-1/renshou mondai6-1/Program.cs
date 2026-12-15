namespace renshou_mondai6_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Enter your number");
                Console.WriteLine("Your Number=" + int.Parse(Console.ReadLine()));
            }
            catch (FormatException)
            {
                Console.WriteLine("error;Your Numberis not a correct number");
            }
            catch(OverflowException )
            {
                Console.WriteLine("error;Your Number is too big.");
            }
            catch(Exception e)
            {
                Console.WriteLine($"予期せぬエラーが発生しました。{e.Message}");
            }
            finally
            {
                Console.WriteLine("Let's end the Programming");
            }
        }
    }
}
