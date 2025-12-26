using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Collections.Specialized.BitVector32;

namespace Smart_Home_Automation_System
{
    public class SqlLogger : ILogger
    {
        public void Log(string message)
        {
            Console.WriteLine(message);
           // System.IO.File.WriteAllText("log.txt", $"Device {deviceType} performed {action}");
        }
    }
}
