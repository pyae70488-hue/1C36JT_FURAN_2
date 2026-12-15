using System.Xml.Linq;

namespace P2_renshu2_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            static void Main(string[] args)
            {
              Student student = new Student();
                student.Name = "大阪情太";
                student.Score = 88;
                Console.WriteLine($"{student.Name}の点数は {student.Score}点です。");
                student.Score = 140;
                Console.WriteLine($"{student.Name}の点数は {student.Score}点です。");
            }
        }
        class Student
        {
            private string _name;
            private int _score;
             
            public string Name
            {
                 get { return _name; }
                set {_name = value; }
            }
            public int Score 
            {
                 get { return _score; }
                 set
                {
                    if(value>=0 && value <=100)
                    {
                        _score = value;
                    }
                    else
                    {
                      _score = 0;
                    }
                }
            }
        }
    }
}
