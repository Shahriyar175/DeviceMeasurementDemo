### Virtual Embedded Measurement System

**Overview**

This project simulates a typical PC-based measurement system architecture where an embedded device communicates with a Windows monitoring application.
The goal was to implement device communication, command handling, and real-time data visualization similar to industrial measurement software.

**Embedded Device (Linux, C++)**
* TCP server implementation
* Simulation of sensor data (temperature, humidity, pressure)
* Lightweight JSON-based data protocol
* Command handling (START / STOP) for measurement control
* Periodic real-time data streaming

**Monitoring Application (Windows, C#, WPF)**
* WPF application following MVVM principles
* TCP client communication with the device
* JSON deserialization of measurement data
* Real-time display of measurement values
* Basic logging and error handling

**Communication Concept**
Client sends control commands: `START, STOP`

Device responds with structured measurement data:
```
{
  "temperature": 24.5,
  "humidity": 48.2,
  "pressure": 1012.8 
}
```
**Purpose of the Project**
* The project was created to deepen practical knowledge in:
* Embedded-to-PC communication
* Measurement software architecture
* Device control and monitoring workflows
