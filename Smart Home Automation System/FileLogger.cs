using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Collections.Specialized.BitVector32;

namespace Smart_Home_Automation_System
{
    public class FileLogger : ILogger
    {
        public void Log(string message)
        {
            System.IO.File.AppendAllText("log.txt", $"[File]: {message}\n");
            Console.WriteLine("ZFile logger is in play!!!!");

        }
    }
}
