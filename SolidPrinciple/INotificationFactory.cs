using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciple
{
    public interface INotificationFactory
    {
        INotification Create(string type);
    }
}
