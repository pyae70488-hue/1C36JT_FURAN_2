
using System;
using System.Collections.Generic;
using System.Linq;

namespace p2_enshu3_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> list = new List<string>
            {
                "First",
                "Second",
                "Third",
                "Fourth",
                "Fifth"
            };

            // 要素を表示する
            int i = 1;
            foreach (var item in list)
            {
                Console.WriteLine($"{i}番目の要素: {item}");
                i++;
            }

            Console.WriteLine("------------------------------");

            // 要素"ZERO"を追加する
            list.Insert(0, "ZERO");

            // 要素"Second"を削除する
            list.Remove("Second");
            // 要素"First"を削除する
            list.Remove("First");

            // 変更したListの要素を表示する
            int j = 1;
            foreach (var item in list)
            {
                Console.WriteLine($"{j}番目の要素: {item}");
                j++;
            }

            Console.WriteLine("------------------------------");

            // 要素が"F"で始まる要素を抽出する
            var f = list.Where(item => item.StartsWith("F")).ToList();

            // 要素が"F"で始まる要素を表示する
            int k = 1;
            foreach (var item in f)
            {
                Console.WriteLine($"{k}番目の要素: {item}");
                k++;
            }
        }
    }
}
