using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciple
{
    internal class PushNotification : INotification
    {
        public void sendMessage(string message)
        {
            Console.WriteLine("Connecting to Push Server...");
            Console.WriteLine("Sending PUSH: " + message);
        }
    }
}
