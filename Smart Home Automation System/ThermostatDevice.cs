using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Home_Automation_System
{
    internal class ThermostatDevice : ITemperatureControllable
    {
        private int tempDevice = 0;
        public void SetTemperature(int temp)
        {
            tempDevice = temp;
        }
    }
}
