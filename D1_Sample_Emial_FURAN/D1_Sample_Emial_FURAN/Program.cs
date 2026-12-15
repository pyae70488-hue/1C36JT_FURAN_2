
namespace D1_Sample_Emial_FURAN
{
    internal class Program
    {
        static void Main(string[] args)
        {
          // Isend sender= new EmailSender();
            Isend sender = new Linesender();
            NotificationService notificationService = new NotificationService(sender);
            notificationService.Notify("Hello, this is a notification message.");
        }
    }
}
