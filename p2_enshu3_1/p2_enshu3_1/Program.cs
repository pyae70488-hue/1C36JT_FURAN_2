namespace p2_enshu3_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> animals = new List<string>();
            animals.Add("1.Lion");
            animals.Add("2.Tiger");
            animals.Add("3.Elephant");
            animals.Add("4.Panda");
            animals.Add("5.Bear");
            animals.Add("6.Bear");
            animals.Add("7.Koala");
            animals.Add("8.Monkey");
            foreach (string animal in animals)
            {
                Console.WriteLine(animal);
            }
            animals.RemoveAt(4);
            {
                foreach (string animal in animals)
                {
                    Console.WriteLine(animal);
                }
            }
            animals.Contains("7.Koala");
            {
                if (animals.Contains("7.Koala"))
                {
                    Console.WriteLine("7.Koala is in the list.");
                }
                else
                {
                    Console.WriteLine("7.Koala is not in the list.");
                }
            }
            animals.Contains("5.Penguin");
            {
                if (animals.Contains("5.Penguin"))
                {
                    Console.WriteLine("5.Penguin is in the list.");
                }
                else
                {
                    Console.WriteLine("5.Penguin is not in the list.");
                }
            }
            animals.Insert(4, "5.Penguin");
            {
                foreach (string animal in animals)
                {
                    Console.WriteLine(animal);
                }
            }
            foreach (string animal in animals)
            {
                Console.WriteLine(animal);
            }
        }
    }
}
