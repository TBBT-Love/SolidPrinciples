using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Home_Automation_System
{
    public class SqlDeviceRepository : IDeviceRepository
    {
        public void SaveState()
        {
            // In a real app, this would use Entity Framework or Dapper
            Console.WriteLine("[Database]: Saved current device states to SQL Server.");
        }
    }
}
