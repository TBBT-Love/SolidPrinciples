using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterfaceSegregationPrinciple.After
{
    public class Designer : IDesignable
    {
        public void canDesign()
        {
            Console.WriteLine("Can design!!");
        }
    }
}
