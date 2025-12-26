using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DependencyInversionPrinciple.Before
{
    public class NotificationApp
    {
        // VIOLATION: NotificationApp is stuck with GmailService.
        // If we want to use Outlook, we have to change this class!
        private readonly GmailService _gmail = new GmailService();

        public void Send(string message)
        {
            _gmail.SendEmail(message);
        }
    }
}
