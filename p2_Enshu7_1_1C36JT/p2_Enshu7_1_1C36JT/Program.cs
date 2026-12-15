using System;
using p2_Enshu7_1_1C36JT.Models;
namespace p2_Enshu7_1_1C36JT
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("メニュー登録を行います。");
            Console.WriteLine("メニュー名を入力してください。");
            string name = Console.ReadLine();
            Console.WriteLine("価格を入力してください。");
            int price = int.Parse(Console.ReadLine());


            Console.WriteLine($"{name}の価格は{price}円を登録します。");

            using (Menucontext context = new Menucontext())
            {
                Menu menu = new Menu();
                menu.MenuName = name;
                context.Menus.Add(menu);
                context.SaveChanges();
            }
            Console.WriteLine("登録が完了しました。");
        }
    }
}
