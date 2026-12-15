using TM_Renshu4;

Console.Write("乗車駅の駅番号を入力してください＞");
string on = Console.ReadLine();
Console.Write("降車駅の駅番号を入力してください＞");
string off = Console.ReadLine();
Console.Write("子どもかどうかを入力してください(Y/N)＞");
bool isChild = "Y".Equals(Console.ReadLine());

CalcFare calcFare  = new CalcFare();
int fare = calcFare.GetFare(on, off, isChild);
Console.WriteLine($"運賃は{fare}円です。");