using DependencyInversionPrinciple.After;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DependencyInversionPrinciple.Before
{
    public class NotificationAppAfter
    {
        // VIOLATION: NotificationApp is stuck with GmailService.
        // If we want to use Outlook, we have to change this class!
        private readonly IMessageInterface _message;
        public NotificationAppAfter(IMessageInterface imi) { 
            _message = imi;
        }
        public void Send(string message)
        {
            _message.SendEmail(message);
        }
    }
}

