namespace DISample1
{
    // ルールに従って、実際の機能を作る（英語バージョン）
    public class EnglishGreeting
    {
        public void SayHello() => Console.WriteLine("Hello World!");
    }

    // 別の機能も作ってみる（日本語バージョン）
    public class JapaneseGreeting
    {
        public void SayHello() => Console.WriteLine("こんにちは、世界！");
    }

    // 挨拶機能を使う人（このクラスは具体的な挨拶の内容を知らなくていい）
    public class Person
    {
        // 具体的なクラス（EnglishGreeting）に直接依存してしまう
        private EnglishGreeting _greeting;
        //private JapaneseGreeting _greeting;

        // コンストラクタ
        public Person()
        {
            // ★ここが「密結合」の原因！
            // 自分で new EnglishGreeting() をしてしまっています。
            // これにより、このPersonクラスは「英語で挨拶すること」に固定されてしまいました。
            _greeting = new EnglishGreeting();
            //_greeting = new JapaneseGreeting();
        }

        public void Speak()
        {
            _greeting.SayHello();
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            // 英語の挨拶を渡して注入
            // Personがゲーム機、EnglishGreetingというソフトウェアがついてそれしか使えない
            // JapaneseGreetingに変えたければPersonクラス(ゲーム機)を修正しないといけない
            var person = new Person();
            person.Speak(); // 出力: Hello World!
        }
    }
}
