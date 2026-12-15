namespace DISample2
{
    // DISample1の改良：インターフェイスの導入
    // 1. 「挨拶する機能」のルールを決める（インターフェース）
    public interface IGreeting
    {
        void SayHello();
    }

    // 2. ルールに従って、実際の機能を作る（英語バージョン）
    public class EnglishGreeting : IGreeting
    {
        public void SayHello() => Console.WriteLine("Hello World!");
    }

    // 2. 別の機能も作ってみる（日本語バージョン）
    public class JapaneseGreeting : IGreeting
    {
        public void SayHello() => Console.WriteLine("こんにちは、世界！");
    }

    // 3. 挨拶機能を使う人（このクラスは具体的な挨拶の内容を知らなくていい）
    public class Person
    {
        // DISample1の改良：インターフェイスのインスタンスを保持
        private readonly IGreeting _greeting;

        // DISample1の改良：★ここがポイント！
        // 自分で new EnglishGreeting() せず、
        // ここでは、コンストラクタの引数を用いて
        // 外からIGreeting greetingを渡してもらう
        // これが「依存性の注入（Dependency Injection）」の基本形
        public Person(IGreeting greeting)
        {
            _greeting = greeting;
        }

        public void Speak()
        {
            _greeting.SayHello();
        }
    }

    // 実行部分
    class Program
    {
        static void Main()
        {
            // DISample1の改良：引数を使うのでPersonクラスの修正は不要！
            // 英語の挨拶を渡して注入
            // Personがゲーム機、EnglishGreetingというソフトウェアを外から差し込み使う
            var personEnglish = new Person(new EnglishGreeting());
            personEnglish.Speak(); // 出力: Hello World!

            // 日本語の挨拶に切り替えて注入（Personクラスの修正は不要！）
            // Personがゲーム機、JapaneseGreetingというソフトウェアを外から差し込み使う
            var personJapanese = new Person(new JapaneseGreeting());
            personJapanese.Speak(); // 出力: こんにちは、世界！
        }
    }
}
