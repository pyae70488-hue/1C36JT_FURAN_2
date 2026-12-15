using Enshu3_1_Test;

internal class WeightChecker_Test
{
    [Fact]
    public void CheckerWight_Test01()
    {
        WeightChecker_Test checker = new WeightChecker_Test();
        string result = checker.CheckWeight("100");
        Assert.Equal("22", result);
    }
    [Fact]
    public void CheckerWight_Test02()
    {
        WeightChecker_Test checker = new WeightChecker_Test();
        string result = checker.CheckWeight("99");
        Assert.Equal("100以上が対象", result);
    }
    [Fact]
    public void CheckerWight_Test03()
    {
        WeightChecker_Test checker = new WeightChecker_Test();
        string result = checker.CheckWeight("abc");
        Assert.Equal("入力エーラー", result);
    }
    [Fact]
    public void CheckerWight_Test04()
    {
        WeightChecker_Test checker = new WeightChecker_Test();
        string result = checker.CheckWeight("");
        Assert.Equal("入力エラー", result);
    }
}
