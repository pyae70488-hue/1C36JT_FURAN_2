namespace P_練習問題３_１
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> fruits = new List<string>();
            fruits.Add("1. Apple");
            fruits.Add("2. Banana");
            fruits.Add("3. Orange");
            fruits.Add("4. Grape");
            fruits.Add("5. Peach");
            fruits.Add("6. Mango");
            fruits.Add("7. grape1");
            fruits.Add("8. grape2");
            fruits.Add("9. Melon");
            fruits.Add("10. Raspberry");
            foreach (var fruit in fruits)
            {
                Console.WriteLine(fruit);
            }
            // Remove the 7th element (index 6) from the list
            fruits.RemoveAt(6);
            foreach (var fruit in fruits)
            {
                Console.WriteLine(fruit);
            }
            if (fruits.Contains("6. Mango"))
            {
                Console.WriteLine("The list contains Mango.");
            }
            else
            {
                Console.WriteLine("The list does not contain Mango.");
            }
            if(fruits.Contains("8.Lemon"))
            {               
                Console.WriteLine("The list contains Lemon.");
            }
            else
            {
                Console.WriteLine("The list does not contain Lemon.");
            }
            fruits.Insert(6, "7. Lemon");
            foreach (var fruit in fruits)
            {
                Console.WriteLine(fruit);
            }
        }
    }
}
