using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Home_Automation_System
{
    public class SmartHomeManager
    {
        // Violation: SRP - Handles device logic, persistence, and notifications
        // Violation: OCP - Adding a new device type requires modifying this class
        // Violation: DIP - Depends on concrete classes instead of abstractions

        private readonly ILogger _logger;
        private readonly IDeviceRepository _repository;
        private ICommand _command;
        public SmartHomeManager(ILogger logger, IDeviceRepository repository)
        {
            _logger = logger;
            _repository = repository;
        }
        public void Execute(ICommand command)
        {
            _logger.Log($"Executing command: {command.GetType().Name}");

            command.Execute();

            _repository.SaveState(); // SRP: Responsibility for persistence is delegated
            _logger.Log("Action completed and state saved.");
        }
        //public void ManageDevice(string deviceType, string action)
        //{
        //    //setup 
           
        //    if (deviceType == "Light")
        //    {
        //        if (action == "On")
        //            _logger.Log("Light turned on.");
        //        else if (action == "Off")
        //            _logger.Log("Light turned off.");
        //    }
        //    else if (deviceType == "Thermostat")
        //    {
        //        // Violation: LSP - If Thermostat had a "SetDimmer" method, it would fail here
        //        if (action == "Heat")
        //            _logger.Log("Heating started.");
        //    }

        //    // Hardcoded Logging (Violation: DIP)
        //    System.IO.File.WriteAllText("log.txt", $"Device {deviceType} performed {action}");

        //    // Hardcoded Database (Violation: SRP)
        //    _logger.Log("Saving status to SQL Server...");
        //}
    }

    // Violation: ISP - A simple light bulb shouldn't be forced to implement RecordVideo()

}
