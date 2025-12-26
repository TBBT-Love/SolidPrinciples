using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Home_Automation_System
{
    public class LightBulbDevice : ISwitchable
    {
        private bool _bulbState = false;
        public bool IsDeviceOn
        {
            get
            {
                return _bulbState;
            }
        }

        public void PowerOff()
        {
            _bulbState = false;
            Console.WriteLine("Light is now OFF.");
        }

        public void PowerOn()
        {
            _bulbState = true;
            Console.WriteLine("Light is now ON.");
        }
    }
}
