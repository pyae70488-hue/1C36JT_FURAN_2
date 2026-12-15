using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 練習問題１_１
{
    class Book_of_Price
    {
        public Book_of_Price() { }
        private int sum;
        public string GetBookName(int bookID)
        {
            Console.WriteLine("Enter the ID of BOOK");
            int book = int.Parse(Console.ReadLine());
            if (book == 1)
                return "C# BOOK";
            else if (book == 2)
                return "アリゴリズム";
            else if (book == 3)
                return "Object指向";
            else
                return "Not Found";

        }
        public int GetBookPrice(int bookID)
        {
            if (bookID == 1)
                return 2800;
            else if (bookID == 2)
                return 2600;
            else if (bookID == 3)
                return 3000;
            else
                return 0;
        }
        public void CalcSum(int price,int number)
        {
            sum = price * number;
        }
        public int GetSum()
            { return sum; }

    }
}
