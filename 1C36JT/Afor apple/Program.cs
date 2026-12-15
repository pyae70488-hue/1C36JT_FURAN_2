namespace _1C36JT
{
    internal class Program
    {
        static void Main(string[] args)
        {
            C_Syain[] Syain = new C_Syain[10];

            Syain[0] = new C_Syain("Wada", -2);
            Syain[1] = new C_Syain("Tanaka", 0);
            Syain[2] = new C_Syain("Abe", 3);
            Syain[3] = new C_Syain("Ikeda", 6);
            Syain[4] = new C_Syain("", -2);
            Syain[5] = new C_Syain("Sato", 1);
            Syain[6] = new C_Syain("Ootani", 5);
            Syain[7] = new C_Syain("", -2);
            Syain[8] = new C_Syain("", -2);
            Syain[9] = new C_Syain("", -2);

            int Head = 2;

            Console.WriteLine("初期状態");
            DisplayList();

            Console.WriteLine();
            Console.WriteLine("Tanakaを削除");
            DeleteElement("Tanaka");
            DisplayList();

            Console.WriteLine();
            Console.WriteLine("Abeを削除");
            DeleteElement("Abe");
            DisplayList();


            void DisplayList()
            {
                int Ptr;

                Ptr = Head;

                while (Ptr != -2)
                {
                    Console.WriteLine(Syain[Ptr].Key);
                    Ptr = Syain[Ptr].Next;
                }
            }


            void DeleteElement(string Name)
            {
                int Before = -1, Ptr;

                Ptr = Head;

                while (Ptr != -2)
                {
                    if (Syain[Ptr].Key == Name)
                    {
                        if (Before == -1)
                        {
                            Head = Syain[Ptr].Next;
                        }
                        else
                        {
                            Syain[Before].Next =
                                Syain[Ptr].Next;
                        }

                        break;
                    }

                    Before = Ptr;
                    Ptr = Syain[Ptr].Next;
                }
            }
        }
    }
}

public class C_Syain
{
    public string Key;
    public int Next;

    public C_Syain(string key, int next)
    {
        this.Key = key;
        this.Next = next;
    }
}
