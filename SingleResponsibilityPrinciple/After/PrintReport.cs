using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SingleResponsibilityPrinciple.After
{
    public class PrintReport : IPrintReport
    {
       public void PrintReportFromPrinter()
        {
            Console.WriteLine("Report has been printed!!!");

        }
       
    }
}
