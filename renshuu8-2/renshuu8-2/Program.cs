using System.ComponentModel;

namespace renshuu8_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
          Calc calc= new Calc();
            int n;
            n = calc.add(4,8);
            calc.disp(n);
            boss b=new boss();
            int m;
            m = b.add(4,8);
            b.disp(m);
            top t=new top();
            int p;
            p = t.add(4,8);
            t.disp(p);
        }

    }
}
