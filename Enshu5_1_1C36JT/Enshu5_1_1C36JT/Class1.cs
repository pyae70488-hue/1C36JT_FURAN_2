using System;

class Program
{
    public void Main(string[] args)
    {
        ConstellationChecker checker = new ConstellationChecker();

        Console.Write("月を入力してください：");
        string month = Console.ReadLine();

        Console.Write("日を入力してください：");
        string day = Console.ReadLine();

        string result = checker.GetConstellation(month, day);

        Console.WriteLine(result);
    }
}