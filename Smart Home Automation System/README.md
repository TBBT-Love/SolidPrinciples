# This is a Large Heading
**This text should be bold**
* This is a bullet point

# The Challenge: Smart Home Automation System

You are building a system that manages different devices (Lights, Thermostats, 
Security Cameras). Currently, the code is a "God Class" that handles everything
from hardware communication to logging and database management.

**Exercise Requirements**
Your task is to refactor this into a clean, SOLID-compliant architecture. Follow these 
constraints:

1. SRP (Single Responsibility)
Create separate classes for:

Hardware Control: Logic for specific devices.

Logging: A service that handles where logs go.

Persistence: A repository to handle saving state (e.g., to a database).

2. OCP (Open/Closed)
Ensure that if I want to add a "Smart Blind" or a "Robot Vacuum" tomorrow, I can do so by 
1. \adding a new class without changing your SmartHomeManager or AutomationService.

3. LSP (Liskov Substitution)
Ensure that any device you create can be treated as a generic IDevice without throwing 
NotImplementedException. If a device cannot "Record Video," it shouldn't be forced to 
inherit a contract that says it can.

4. ISP (Interface Segregation)
Break the IDevice interface into smaller, specific interfaces:

ISwitchable (Power on/off)

ITemperatureControllable

IVideoStreamer

5. DIP (Dependency Inversion)
The high-level AutomationService should not know about FileLogger or SqlDatabase.
1. It should depend on ILogger and IDataRepository. Use Constructor Injection to
1. pass these dependencies.

**Instructions for Implementation**
* Define Interfaces: Start by defining the granular interfaces (ISP).

* Create Concrete Devices: Implement a PhilipsHueLight and a NestThermostat.

* Create Support Services: Implement an ILogger (Console or File) and a IDeviceRepository.

* The Orchestrator: Create the SmartHomeManager class that accepts a list of devices
* and the support services via its constructor.

**Expected Outcome**
When you are finished, adding a new feature (like sending an SMS alert when a
camera detects motion) should only involve adding one new class and passing it 
into the existing system, rather than rewriting the core logic.