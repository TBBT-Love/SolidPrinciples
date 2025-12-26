using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterfaceSegregationPrinciple.After
{
    public class Developer : ICodeable, ITestable
    {
        public void canCode()
        {
            Console.WriteLine("can Code");
        }

        public void canTest()
        {
            Console.WriteLine("can test");
        }
    }
}
