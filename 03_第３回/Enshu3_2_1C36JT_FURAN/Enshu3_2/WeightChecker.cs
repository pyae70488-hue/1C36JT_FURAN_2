using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Enshu3_2
{
    public class WeightChecker
    {
        public string CalcBmi(string heightStr, string weightStr)
        {
            if (!double.TryParse(heightStr, out double height))
            {
                return "身長が数字以外です";
            }

            if (!double.TryParse(weightStr, out double weight))
            {
                return "体重が数字以外です";
            }

            if (height < 91)
            {
                return "身長が91未満です";
            }

            if (weight < 25)
            {
                return "体重が25未満です";
            }

            double bmi = weight / ((height / 100) * (height / 100));

            return bmi.ToString("F2");
        }
        public string Calcobesity(string bmiStr)
        {
            if (!double.TryParse(bmiStr, out double bmi))
            {
                return "BMI値が正しくありません";
            }

            switch (bmi)
            {
                case double n when n < 18.5:
                    return "低体重";

                case double n when n >= 18.5 && n < 25:
                    return "適正";

                case double n when n >= 25 && n < 30:
                    return "肥満傾向";

                case double n when n >= 30 && n < 35:
                    return "少し肥満";

                case double n when n >= 35 && n < 40:
                    return "肥満";

                case double n when n >= 40:
                    return "肥満度が高い";

                default:
                    return "BMI値が正しくありません";
            }
        }
    }
}
