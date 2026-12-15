using System;

public class ConstellationCheckerTests
{
    public readonly ConstellationChecker checker =
        new ConstellationChecker();

    [Theory]
    // 01 - 08: 入力チェック
    [InlineData("abc", "10", "月を正しく入力してください")]
    [InlineData("", "10", "月を正しく入力してください")]
    [InlineData("3", "abc", "日を正しく入力してください")]
    [InlineData("3", "", "日の範囲で正しく入力してください")]
    [InlineData("13", "15", "月の範囲で正しく入力してください")]
    [InlineData("-1", "10", "月の範囲で正しく入力してください")]
    [InlineData("1", "0", "日の範囲で正しく入力してください")]
    [InlineData("2", "30", "日の範囲で正しく入力してください")]

    // 09 - 32: 星座チェック
    [InlineData("1", "19", "やぎ座")]
    [InlineData("1", "20", "みずがめ座")]
    [InlineData("2", "18", "みずがめ座")]
    [InlineData("2", "19", "うお座")]
    [InlineData("3", "20", "うお座")]
    [InlineData("3", "21", "おひつじ座")]
    [InlineData("4", "19", "おひつじ座")]
    [InlineData("4", "20", "おうし座")]
    [InlineData("5", "20", "おうし座")]
    [InlineData("5", "21", "ふたご座")]
    [InlineData("6", "21", "ふたご座")]
    [InlineData("6", "22", "かに座")]
    [InlineData("7", "22", "かに座")]
    [InlineData("7", "23", "しし座")]
    [InlineData("8", "22", "しし座")]
    [InlineData("8", "23", "おとめ座")]
    [InlineData("9", "22", "おとめ座")]
    [InlineData("9", "23", "てんびん座")]
    [InlineData("10", "23", "てんびん座")]
    [InlineData("10", "24", "さそり座")]
    [InlineData("11", "22", "さそり座")]
    [InlineData("11", "23", "いて座")]
    [InlineData("12", "21", "いて座")]
    [InlineData("12", "22", "やぎ座")]

    public void GetConstellation_Test(
        string month,
        string day,
        string expected)
    {
        string actual = checker.GetConstellation(month, day);

        Assert.Equal(expected, actual);
    }
}