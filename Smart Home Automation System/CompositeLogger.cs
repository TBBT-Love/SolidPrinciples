using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Home_Automation_System
{
    // The "Composite" - It is both an ILogger and a collection of ILoggers
   

    public class CompositeLogger : ILogger
    {
        private readonly List<ILogger> _loggers = new List<ILogger>();
        public void Log(string message)
        {
            // Delegate the log request to every child logger in the list
            foreach (var logger in _loggers)
            {
                logger.Log(message);
            }

        }
        // Method to add individual loggers to the group
        public void AddLogger(ILogger logger)
        {
            _loggers.Add(logger);
        }
    }
}
