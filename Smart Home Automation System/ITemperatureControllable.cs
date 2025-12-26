using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Home_Automation_System
{
    public interface ITemperatureControllable
    {       
      //  private int setTemperature =0;
        void SetTemperature(int temp);
    }
}
