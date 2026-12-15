namespace p2_enshu3_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<(string name, int age)> list = new List<(string name, int age)>
           {
                ("山田　太郎", 35),
                ("佐藤　花子", 28),
                ("田中　健太", 42),
                ("鈴木　由美", 31),
                ("高橋　浩", 25)
           };
            // 年齢が30歳以上の人の名前を出力する
            Console.WriteLine("年齢が30歳以上の人の名前を出力します。");
            foreach (var person in list)
            {
                if (person.age >= 30)
                {
                    Console.WriteLine($"{person.name}" + $"({person.age}歳)");
                }
            }



            //社員の名前を出力する
            Console.WriteLine("社員の名前を出力します。");
            foreach (var person in list)
            {
                Console.WriteLine(person.name);
            }



            //名前に「太」が含まれる人の名前を出力する
            Console.WriteLine("名前に「太」が含まれる人の名前を出力します。");
            foreach (var person in list)
            {
                if (person.name.Contains("太"))
                {
                    Console.WriteLine($"{person.name}" + $"({person.age}歳)");
                }
            }
        }
    }
}
