using System;

class Program
{
    static void Main()
    {
        // 入力
        double weight = double.Parse(Console.ReadLine());
        int area = int.Parse(Console.ReadLine());
        string memberInput = Console.ReadLine();

        bool isMember = (memberInput == "true");

        int baseFee = 0;
        int extraFee = 0;

        // 重さチェック
        if (weight <= 0 || weight >= 25)
        {
            Console.WriteLine("エラー：重さが不正です");
            return;
        }

        if (weight < 5)
            baseFee = 500;
        else if (weight < 15)
            baseFee = 1000;
        else
            baseFee = 2000;

        // 地域チェック
        if (area == 1)
            extraFee = 0;
        else if (area == 2)
            extraFee = 400;
        else if (area == 3)
            extraFee = 1000;
        else
        {
            Console.WriteLine("エラー：地域コードが不正です");
            return;
        }

        int total = baseFee + extraFee;

        // 割引
        if (isMember && total >= 1500)
        {
            total = (int)(total * 0.9);
        }

        Console.WriteLine(total);
    }
}

