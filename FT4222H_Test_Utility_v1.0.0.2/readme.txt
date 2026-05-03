
FT4222H Test Utility
------------------

FT4222H_Test_Utility is a free test tool designed specifically for the FT4222H device. It provides the ability to configure and control the I2C, UART and GPIO interfaces. 
FT4222H_Test_Utility is a free test tool designed specifically for the FT4222H device. It provides the ability to configure and control the SPI, I2C and GPIO interfaces. 
The executable version is hard-coded to work with the default VID and PID. The FT4222H default VID/PID is 0403/601C. The application is built for Windows x64 platform and requires the Microsoft .NET Framework 4.6 or later to run. 
For optimal use, we recommend using the UMFT4222EV-D development module with this utility.

Features of the FT4222H_Test_Utility:
•	Automatic detection of the FT4222H device.
•	Support five core functions: SPI Master, SPI Slave, I2C Master, I2C Slave and GPIO
•	Includes a logging feature for messages during SPI/I2C transfers.
•	Supports loading SPI/I2C commands form an external file.
•	GPIO state display: availability, function, direction, value.
•	All functions are controlled by the LibFT4222.dll library.
•	Supports SPI protocol as defined by LibFT4222.

The FT4222H_Test_Utility is available as a free download from the FTDI Utilities page of the FTDI website
The ANxxx_User_Guide_for_FTDI_FT4222H_Test_Utility is availabile as a free download from the FTDI Application Notes page of the FTDI website.


Source Code
-----------

The vc_src folder contains the source code for FT4222H_Test_Utility. The application is developed using Visual C# 2022, built on .NET Framework 4.6, and targets the x64 platform. For detail function usage please refer to the AN_329_User_Guide_for_LibFT4222.


Release Notes
-------------

1.0.0.2
    LibFT4222H v1.4.8

1.0.0.0
    Initial version.  Windows only.