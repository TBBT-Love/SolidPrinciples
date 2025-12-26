using SingleResponsibilityPrinciple.After;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SingleResponsibilityPrinciple
{
    /*Your Task: This class has three reasons to change (Format change, Storage change, or Printer change). 
     * How would you split this into three classes so that each has only one job?
     * */
    public class ReportManagerAfter
    {
        private readonly IPrintReport _printReport;

        private readonly ICreateReport _createReport;

        private readonly ISaveReport _saveReport;
        public ReportManagerAfter(IPrintReport printReport, ICreateReport createReport, ISaveReport saveReport)
        {
            _printReport = printReport;
            _createReport = createReport;
            _saveReport = saveReport;
        }
        public void CreateReport()
        {
            _createReport.PublishReport();
        }

        public void SaveToFile(string path)
        { /* Logic for File I/O */
            _saveReport.SaveReporttoDB(path);
        }
        public void PrintReport()
        {
            _printReport.PrintReportFromPrinter();
        }
    }
}
