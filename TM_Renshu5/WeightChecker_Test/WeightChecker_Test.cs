using　TM_Enshu5;

namespace WeightChecker_Test
{
    public class WeightChecker_Test
    {
        [Theory]
        [InlineData("91", "25", "30.19")]
        [InlineData("abc", "25", "身長が数字以外です")]
        [InlineData("91", "abc", "体重が数字以外です")]
        [InlineData("", "25", "身長が数字以外です")]
        [InlineData("null", "25", "身長が数字以外です")]
        [InlineData("91", "null", "体重が数字以外です")]
        [InlineData("90", "25", "身長が91未満です")]
        [InlineData("91", "24", "体重が25未満です")]
        public void CalcBmi(string heightStr, string weightStr, string expected)
        {
            WeightChecker checker = new WeightChecker();
            string result = checker.CalcBmi(heightStr, weightStr);
            Assert.Equal(expected, result);
        }
        [Theory]
        [InlineData("17.0", "低体重")]
        [InlineData("18.5", "適正")]
        [InlineData("22.5", "適正")]
        [InlineData("25.0", "BMI値が正しくありません")]
        [InlineData("29.9", "肥満傾向")]
        [InlineData("30.0", "少し肥満")]
        [InlineData("34.9", "少し肥満")]
        [InlineData("35.0", "肥満")]
        [InlineData("39.9", "肥満")]
        [InlineData("40.0", "肥満度が高い")]
        [InlineData("abc", "BMI値が正しくありません")]
        [InlineData("", "BMI値が正しくありません")]
        [InlineData("null", "BMI値が正しくありません")]
        public void CalcObesity_Test(string bmiStr, string expected)
        {
            WeightChecker checker = new WeightChecker();
            string result = checker.CalcObesity(bmiStr);
            Assert.Equal(expected, result);
        }
    }
}
