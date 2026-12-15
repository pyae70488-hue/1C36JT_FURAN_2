namespace P2_練習問題３_２
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //List<(string,int)> fruitsList = new List<(string,int)>();
            List<(string name, int price)> fruitsList = new List<(string, int)>
            {
              ("りんご", 200),
              ("バナナ", 180),
              ("オレンジ", 120),
              ("キウイ", 100),
              ("ぶどう", 980)
            };
            var ExpensiveFruits = fruitsList.Where(f => f.price >= 200).ToList();
            foreach (var fruit in ExpensiveFruits)
            {
                Console.WriteLine($"{fruit.name} : {fruit.price}円");
            }
            var FruitsName = fruitsList.Select(f => f.name).ToArray();
            foreach (var name in FruitsName)
            {
                Console.WriteLine(name);
            }
            var fruitsList2 = fruitsList.Where(f => f.name.StartsWith("ぶ")).ToList();
            foreach (var fruit in fruitsList2)
            {
                Console.WriteLine($"{fruit.name} : {fruit.price}円");
            }
            
        }
    }
}
