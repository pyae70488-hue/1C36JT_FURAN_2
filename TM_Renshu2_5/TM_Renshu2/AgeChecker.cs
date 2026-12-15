using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TM_Renshu2
{
    public class AgeChecker
    {
        public string CheckAge(string ageStr)
        {
            if (int.TryParse(ageStr, out int age))
            {
                if (age <= 0)
                {
                    return "数値入力エラー";
                }
                else if (age >= 18)
                {
                    return "成人です";
                }
                else
                {
                    return "未成年です";
                }
            }
            else
            {
                return "入力エラー";
            }
        }
    }
}
