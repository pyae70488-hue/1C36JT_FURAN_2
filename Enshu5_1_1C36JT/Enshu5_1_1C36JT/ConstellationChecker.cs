using System;

public class ConstellationChecker
{
    public string GetConstellation(string month, string day)
    {
        // 月を整数に変換
        if (!int.TryParse(month, out int m))
        {
            return "月を正しく入力してください";
        }

        // 日を整数に変換
        if (!int.TryParse(day, out int d))
        {
            return "日を正しく入力してください";
        }

        // 月の範囲チェック
        if (m < 1 || m > 12)
        {
            return "月の範囲で正しく入力してください";
        }

        // 日の範囲チェック
        if (d < 1 || d > 31)
        {
            return "日の範囲で正しく入力してください";
        }

        // 星座判定
        if ((m == 1 && d >= 20) || (m == 2 && d <= 18))
            return "みずがめ座";

        if ((m == 2 && d >= 19) || (m == 3 && d <= 20))
            return "うお座";

        if ((m == 3 && d >= 21) || (m == 4 && d <= 19))
            return "おひつじ座";

        if ((m == 4 && d >= 20) || (m == 5 && d <= 20))
            return "おうし座";

        if ((m == 5 && d >= 21) || (m == 6 && d <= 21))
            return "ふたご座";

        if ((m == 6 && d >= 22) || (m == 7 && d <= 22))
            return "かに座";

        if ((m == 7 && d >= 23) || (m == 8 && d <= 22))
            return "しし座";

        if ((m == 8 && d >= 23) || (m == 9 && d <= 22))
            return "おとめ座";

        if ((m == 9 && d >= 23) || (m == 10 && d <= 23))
            return "てんびん座";

        if ((m == 10 && d >= 24) || (m == 11 && d <= 22))
            return "さそり座";

        if ((m == 11 && d >= 23) || (m == 12 && d <= 21))
            return "いて座";

        return "やぎ座";
    }
}