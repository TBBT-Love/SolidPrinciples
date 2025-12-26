using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterfaceSegregationPrinciple.After
{
    public class Manager : ITestable, IManageable
    {
        public void canManage()
        {
            Console.WriteLine("can  manage team");
        }

        public void canTest()
        {
            Console.WriteLine("can test");
        }
    }
}
