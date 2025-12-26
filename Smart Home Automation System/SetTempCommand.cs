using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Home_Automation_System
{
    public class SetTempCommand : ICommand
    {
        private readonly ITemperatureControllable _device;
        private readonly int _temperature;
        public SetTempCommand(ITemperatureControllable temp, int temperature)
        {
            _device = temp;
            _temperature = temperature;

        }
        public void Execute() => _device.SetTemperature(_temperature);
    }
}
