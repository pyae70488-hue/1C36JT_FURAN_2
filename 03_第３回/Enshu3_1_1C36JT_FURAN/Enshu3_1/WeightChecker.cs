using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

   namespace Enshu3_1
{
    public class WeightChecker
    {
        public string CheckWeight(string heighStr)
        {
            double weight = 0.0;
            if (!double.TryParse(heighStr, out double height))
            {
                return "入力エーラー";
            }
            if (height < 100)
            {
                return "100以上が対象";
            }
            weight = ((height / 100) * (height / 100) * 22);
            return weight.ToString();
        }
    }
}
