using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciple
{
    internal class EmailNotification : INotification
    {
        public void sendMessage(string m)
        {
            Console.WriteLine("Connecting to SMTP server...");
            Console.WriteLine("Sending EMAIL: " + m);
        }
    }
}
