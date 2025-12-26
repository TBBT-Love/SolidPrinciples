using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Home_Automation_System
{
    public class TurnOnLightCommand : ICommand
    {
        private readonly ISwitchable _light;
        public TurnOnLightCommand(ISwitchable light) => _light = light;

        public void Execute() => _light.PowerOn();
    }
}
