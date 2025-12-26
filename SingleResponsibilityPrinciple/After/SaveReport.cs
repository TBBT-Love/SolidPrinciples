using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SingleResponsibilityPrinciple.After
{
    public class SaveReport : ISaveReport
    {
        public void SaveReporttoDB(string path)
        {
            Console.WriteLine("Report has been saved to DB!!!");
        }
    }
}
