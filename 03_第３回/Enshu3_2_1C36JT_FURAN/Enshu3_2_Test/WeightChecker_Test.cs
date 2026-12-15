using Enshu3_2;

namespace Enshu3_2_Test
{
    public class WeightChecker_Test
    {
        [Fact]
        public void CalcBmi_Test()
        {
          WeightChecker checker = new WeightChecker();
          string result = checker.CalcBmi("91", "25");
          Assert.Equal("30.19", result);
        }
        [Fact]
        public void CalcBmi_Test2()
        {
          WeightChecker checker = new WeightChecker();
          string result = checker.CalcBmi("abc", "25");
          Assert.Equal("身長が数字以外です.", result);
        }
        [Fact]
        public void CalcBmi_Test3()
        {
          WeightChecker checker = new WeightChecker();
          string result = checker.CalcBmi("91", "abc");
          Assert.Equal("身長が数字以外です.", result);
        }
        [Fact]
        public void CalcBmi_Test4()
        {
          WeightChecker checker = new WeightChecker();
          string result = checker.CalcBmi("", "25");
          Assert.Equal("身長が数字以外です.", result);
        }
        [Fact]
        public void CalcBmi_Test5()
        {
          WeightChecker checker = new WeightChecker();
          string result = checker.CalcBmi("91", "");
          Assert.Equal("体重が数字以外です.", result);
        }
        [Fact]
        public void CalcBmi_Test6()
        {
          WeightChecker checker = new WeightChecker();
          string result = checker.CalcBmi("90", "25");
          Assert.Equal("身長が91未満です.", result);
        }
        [Fact]
        public void CalcBmi_Test7() 
            {
             WeightChecker checker = new WeightChecker();
             string result = checker.CalcBmi("91", "24");
             Assert.Equal("体重が25未満です.", result);
        }
        [Fact]
        public void Calcobes_Test1()
        { 
          WeightChecker checker = new WeightChecker();
          string result = checker.Calcobesity("17");
          Assert.Equal("低体重", result);
        }
        [Fact]
        public void Calcobes_Test2()
        { 
          WeightChecker checker = new WeightChecker();
          string result = checker.Calcobesity("18.5");
          Assert.Equal("適正", result);
        }
        [Fact]
        public void Calcobes_Test3()
        { 
          WeightChecker checker = new WeightChecker();
          string result = checker.Calcobesity("22.0");
          Assert.Equal("適正", result);
        }
        [Fact]
        public void Calcobes_Test4()
        { 
          WeightChecker checker = new WeightChecker();
          string result = checker.Calcobesity("25.0");
          Assert.Equal("肥満傾向", result);
        }
        [Fact]
        public void Calcobes_Test5()
        { 
          WeightChecker checker = new WeightChecker();
          string result = checker.Calcobesity("29.9");
          Assert.Equal("肥満傾向", result);
        }
        [Fact]
        public void Calcobes_Test6()
        { 
          WeightChecker checker = new WeightChecker();
          string result = checker.Calcobesity("30.0");
          Assert.Equal("少し肥満", result);
        }
        [Fact]
        public void Calcobes_Test7()
        { 
          WeightChecker checker = new WeightChecker();
          string result = checker.Calcobesity("34.9");
          Assert.Equal("少し肥満", result);
        }
        [Fact]
        public void Calcobes_Test8()
        { 
          WeightChecker checker = new WeightChecker();
          string result = checker.Calcobesity("35.0");
          Assert.Equal("肥満", result);
        }
        [Fact]
        public void Calcobes_Test9()
        { 
          WeightChecker checker = new WeightChecker();
          string result = checker.Calcobesity("39.9");
          Assert.Equal("肥満", result);
        }
        [Fact]
        public void Calcobes_Test10()
        { 
          WeightChecker checker = new WeightChecker();
          string result = checker.Calcobesity("40.0");
          Assert.Equal("肥満度が高い", result);
        }
        [Fact]
        public void Calcobes_Test11()
        { 
          WeightChecker checker = new WeightChecker();
          string result = checker.Calcobesity("abc");
          Assert.Equal("BMI値が正しくありません。", result);
        }
        [Fact]
        public void Calcobes_Test12()
        { 
          WeightChecker checker = new WeightChecker();
          string result = checker.Calcobesity("");
          Assert.Equal("BMI値が正しくありません。", result);
        }
    }
}
