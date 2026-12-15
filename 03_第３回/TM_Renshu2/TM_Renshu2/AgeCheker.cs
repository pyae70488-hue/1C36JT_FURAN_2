using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TM_Renshu2
{
    public class AgeCheker
    {
        public string CheckAge(string ageStr)
        {
            int age = int.Parse(ageStr);

            if (age >= 18)
            {
                return  "成人";
            }
            else
            {
                return  "未成年";
            }
        }
    }
}
