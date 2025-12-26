using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Home_Automation_System
{
    public interface ISwitchable
    {
        bool IsDeviceOn { get; }
        void PowerOn();
        void PowerOff();
    }
}
