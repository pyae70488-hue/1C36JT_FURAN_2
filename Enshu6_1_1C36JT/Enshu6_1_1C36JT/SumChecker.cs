
namespace Enshu6_1_1C36JT
{
    public class SumChecker
    {
        public string CheckSum(string num1, string num2)
        {
            // Check the first number
            if (!int.TryParse(num1, out int first))
            {
                return "The First Number is invalid. Please enter valid integers.";
            }

            // Check the second number
            if (!int.TryParse(num2, out int second))
            {
                return "The Second Number is invalid. Please enter valid integers.";
            }

            // Calculate the sum
            return (first + second).ToString();
        }
    }
}
