// See https://aka.ms/new-console-template for more information
using Smart_Home_Automation_System;

Console.WriteLine("Starting Smart Home Automation System!!!");
// 1. Setup Infrastructure (DIP)
var FileLogger = new FileLogger();
var SqlLogger = new SqlLogger();


var multiLogger = new CompositeLogger();
multiLogger.AddLogger(FileLogger);
multiLogger.AddLogger(SqlLogger);

var repo = new SqlDeviceRepository();

// 2. The Orchestrator (Manager) - It only cares about abstractions
var manager = new SmartHomeManager(multiLogger, repo);

// 3. Concrete Devices
var kitchenLight = new LightBulbDevice();
var livingRoomThermostat = new ThermostatDevice();

// 4. Wrap Actions in Commands (OCP)
// Notice: The Manager doesn't know these are "Lights" or "Thermostats"
var lightOn = new TurnOnLightCommand(kitchenLight);
var setTemp = new SetTempCommand(livingRoomThermostat, 22);

// 5. Execution
manager.Execute(lightOn);
manager.Execute(setTemp);

Console.ReadLine();