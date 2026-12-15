using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TM_Enshu5
{
    public class WeightChecker
    {
        public string CalcBmi(string heightStr, string weightStr)
        {
            // ၁။ အရပ် (Height) ကို ကိန်းဂဏန်း ဟုတ်/မဟုတ် စစ်ဆေးခြင်း
            if (!double.TryParse(heightStr, out double height))
            {
                return "身長が数字以外です";
            }

            // ၂။ ကိုယ်အလေးချိန် (Weight) ကို ကိန်းဂဏန်း ဟုတ်/မဟုတ် စစ်ဆေးခြင်း
            if (!double.TryParse(weightStr, out double weight))
            {
                return "体重が数字以外です";
            }

            // ၃။ အရပ်က 91 ထက် ငယ်/မငယ် စစ်ဆေးခြင်း
            if (height < 91)
            {
                return "身長が91未満です";
            }

            // ၄။ ကိုယ်အလေးချိန်က 25 ထက် ငယ်/မငယ် စစ်ဆေးခြင်း
            if (weight < 25)
            {
                return "体重が25未満です";
            }

            // ၅။ BMI တွက်ချက်ခြင်း (height ကို စင်တီမီတာမှ မီတာသို့ ပြောင်းရန် 100 ဖြင့်စားပါ)
            double heightInMeters = height / 100.0;
            double bmi = weight / (heightInMeters * heightInMeters);

            // ဒဿသမ ၂ လုံးအထိ ပြန်ထုတ်ပေးရန် ("F2" သုံးပါ)
            return bmi.ToString("F2");
        }


        public string CalcObesity(string bmiStr)
        {
            if(!double.TryParse(bmiStr,out double bmi))
            {
                return "BMI値が正しくありません";
            }
            switch(bmi)
            {
                case double n when n < 18.5:
                    return "低体重";
                case double n when (n >= 18.5 && n < 25):
                    return "適正";
                case double n when (n > 25 && n < 30):
                    return "肥満傾向";
                case double n when (n >= 30 && n < 35):
                    return "少し肥満";
                case double n when (n >= 35 && n < 40):
                    return "肥満";
                case double n when n >= 40:
                    return "肥満度が高い";
                default:
                    return "BMI値が正しくありません";
            }
        }
    }
}
