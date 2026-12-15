using p2_Renshu7_1.Models;
namespace p2_Renshu7_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Member member = new Member();
            using (MemberContext Context = new MemberContext())
            {
                // member.MemberName = "田中二郎";
                // member.MemberTel = "090-1234-5679";

                // Context.Members.Add(member);
                // Context.SaveChanges();
            }
            using (MemberContext Context = new MemberContext())
            {
                //SELECT*FROM Member を行っています。
                foreach (Member m in Context.Members)
                {
                    Console.WriteLine($"{m.MemberName}さんの電話番号:{m.MemberTel}");
                }
            }
            using (MemberContext Context = new MemberContext())
            {
                Member m = Context.Members.First();
                m.MemberName = "佐藤三郎";
                Context.SaveChanges();
            }
            using (MemberContext Context = new MemberContext())
            {
                Member m = Context.Members.First();
                Context.Members.Remove(m);
                Context.SaveChanges();
            }
        }
    }
}
