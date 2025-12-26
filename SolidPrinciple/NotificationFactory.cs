using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciple
{
    internal class NotificationFactory : INotificationFactory
    {
        public INotification Create(string type)
        {
            switch (type)
            {
                case "SMS":
                    return new SMSNotification();
                case "Push": 
                    return new PushNotification();
                case "Email":
                    return new EmailNotification();
                default:
                    throw new Exception("Invalid Notification type!!");

            }
        }
    }
}
