using System.Linq.Expressions;

namespace _1C36JTFuran_kadai6_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n = 0;
            try
            {
                Console.WriteLine("Put your number.");
                n = int.Parse(Console.ReadLine());
                Console.WriteLine("Your number is " + n);
            }
            catch (FormatException)
            {
                Console.WriteLine("your number is wrong number");
                return;
            }
            catch (OverflowException)
            {
                Console.WriteLine("your number is too big.");
                return;
            }
            catch (Exception e)
            {
                Console.WriteLine($"よきせいぬえらーがはっせいしました。{e.Message}");
                return;
            }
            int s = 0;
            try
            {
                checked
                {
                    for(int i=1;i<n;i++)
                    {
                        s += i;
                    }
                }
                Console.WriteLine($"This is the result of 1 to{n}" + "=" + s);
            }
            catch (OverflowException)
            {
                Console.WriteLine("The result is too big.");
                return;
            }
            finally
            {
                Console.WriteLine("Let's end the Program.");
            }
           
        }
            
    }
}
