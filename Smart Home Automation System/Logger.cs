using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Home_Automation_System
{
    public class Logger: ILogger
    {
        public Logger() { }

        public void Log(string message) { 
        Console.WriteLine(message);
        }
    }
}
