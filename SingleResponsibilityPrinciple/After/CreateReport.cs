using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SingleResponsibilityPrinciple.After
{
    public class CreateReport : ICreateReport
    {
        public void PublishReport()
        {
            Console.WriteLine("Report has been published!!!");
        }
    }
}
