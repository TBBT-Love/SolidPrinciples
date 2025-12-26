using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DependencyInversionPrinciple.After
{
    public interface IMessageInterface
    {
        public void SendEmail(string msg);
        //{
        //    Console.WriteLine("Gmail: " + msg);
        //}
    }
}
