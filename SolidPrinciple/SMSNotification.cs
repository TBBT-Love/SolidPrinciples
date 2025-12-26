using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciple
{
    internal class SMSNotification : INotification
    {
        public void sendMessage(string message)
        {
            Console.WriteLine("Connecting to SMS Gateway...");
            Console.WriteLine("Sending SMS: " + message);
        }
    }
}
