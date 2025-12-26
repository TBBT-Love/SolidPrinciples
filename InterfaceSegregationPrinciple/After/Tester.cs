using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterfaceSegregationPrinciple.After
{
    public class Tester : ITestable
    {
        public void canTest()
        {
            Console.WriteLine("can test");
        }
    }
}
