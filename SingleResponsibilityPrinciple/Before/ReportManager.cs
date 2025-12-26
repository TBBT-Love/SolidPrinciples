using SingleResponsibilityPrinciple.After;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SingleResponsibilityPrinciple.Before
{
    /*Your Task: This class has three reasons to change (Format change, Storage change, 
     * or Printer change). 
     * How would you split this into three classes so that each has only one job?
     * */
    public class ReportManager
    {
        public void CreateReport() { /* Logic to format data */ }
        public void SaveToFile(string path) { /* Logic for File I/O */ }
        public void PrintReport() { /* Logic for Printer drivers */ }

    }
}
