using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace D1_Sample_Emial_FURAN
{
    internal class NotificationService
    {
        private readonly Isend _sender;
        public NotificationService(Isend sender)
            {
            _sender = sender;
            }
        public void Notify(string message)
        {
            _sender.Send(message);
        }

    }
}
