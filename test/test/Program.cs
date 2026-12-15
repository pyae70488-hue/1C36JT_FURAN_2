namespace test
{
    internal class Program
    {
       
        

            static void Main(string[] args)
            {

                int i = 8, k = 0;
                for (int j = 0; j < i; j++)

                    switch (j)
                    {

                        case 2:
                        case 4:
                            j += 1;
                            break;
                        case 7:
                            k += 3;
                            break;
                        default:
                            k += 2;
                            break;

                    }

                Console.WriteLine(k);

            }
        }
    }

