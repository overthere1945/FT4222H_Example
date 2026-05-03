using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.Diagnostics;
using static FT4222H_NET.FT4222H;

namespace FT4222H_NET
{
    public class FT4222H
    {
        #region D2XX Function
        const String FTD2XXName = "ftd2xx.dll";
        [DllImport(FTD2XXName)]
        private static extern FT_STATUS FT_CreateDeviceInfoList(ref UInt32 numdevs);

        [DllImport(FTD2XXName)]
        private static extern FT_STATUS FT_GetDeviceInfoDetail(UInt32 index, ref UInt32 flags, ref FT_DEVICE chiptype, ref UInt32 id, ref UInt32 locid, byte[] serialnumber, byte[] description, ref IntPtr ftHandle);

        [DllImport(FTD2XXName)]
        private static extern FT_STATUS FT_OpenEx(uint pvArg1, int dwFlags, ref IntPtr ftHandle);

        [DllImport(FTD2XXName)]
        private static extern FT_STATUS FT_Close(IntPtr ftHandle);

        [DllImport(FTD2XXName)]
        private static extern FT_STATUS FT_GetLibraryVersion(ref UInt32 lpdwLibraryVersion);

        [DllImport(FTD2XXName)]
        private static extern FT_STATUS FT_GetDriverVersion(IntPtr ftHandle, ref UInt32 lpdwDriverVersion);

        public const byte FT_OPEN_BY_SERIAL_NUMBER = 1;
        public const byte FT_OPEN_BY_DESCRIPTION = 2;
        public const byte FT_OPEN_BY_LOCATION = 4;

        private enum FT_STATUS
        {
            FT_OK,
            FT_INVALID_HANDLE,
            FT_DEVICE_NOT_FOUND,
            FT_DEVICE_NOT_OPENED,
            FT_IO_ERROR,
            FT_INSUFFICIENT_RESOURCES,
            FT_INVALID_PARAMETER,
            FT_INVALID_BAUD_RATE,

            FT_DEVICE_NOT_OPENED_FOR_ERASE,
            FT_DEVICE_NOT_OPENED_FOR_WRITE,
            FT_FAILED_TO_WRITE_DEVICE,
            FT_EEPROM_READ_FAILED,
            FT_EEPROM_WRITE_FAILED,
            FT_EEPROM_ERASE_FAILED,
            FT_EEPROM_NOT_PRESENT,
            FT_EEPROM_NOT_PROGRAMMED,
            FT_INVALID_ARGS,
            FT_NOT_SUPPORTED,
            FT_OTHER_ERROR,
            FT_DEVICE_LIST_NOT_READY,
        }

        public enum FT_DEVICE
        {
            FT_DEVICE_BM,
            FT_DEVICE_AM,
            FT_DEVICE_100AX,
            FT_DEVICE_UNKNOWN,
            FT_DEVICE_2232C,
            FT_DEVICE_232R,
            FT_DEVICE_2232H,
            FT_DEVICE_4232H,
            FT_DEVICE_232H,
            FT_DEVICE_X_SERIES,
            FT_DEVICE_4222H_0,
            FT_DEVICE_4222H_1_2,
            FT_DEVICE_4222H_3,
            FT_DEVICE_4222_PROG,
            FT_DEVICE_900,
            FT_DEVICE_930,
            FT_DEVICE_UMFTPD3A,
            FT_DEVICE_2233HP,
            FT_DEVICE_4233HP,
            FT_DEVICE_2232HP,
            FT_DEVICE_4232HP,
            FT_DEVICE_233HP,
            FT_DEVICE_232HP,
            FT_DEVICE_2232HA,
            FT_DEVICE_4232HA,
            FT_DEVICE_232RN,
        }

        public class FT_DEVICE_INFO_NODE
        {
            //     Indicates device state. Can be any combination of the following: FT_FLAGS_OPENED
            public uint Flags;
            //     Indicates the device type. Can be one of the following: FT_DEVICE_232R, FT_DEVICE_2232C,
            //     FT_DEVICE_BM, FT_DEVICE_AM, FT_DEVICE_100AX or FT_DEVICE_UNKNOWN
            public FT_DEVICE Type;
            //     The Vendor ID and Product ID of the device
            public uint ID;
            //     The physical location identifier of the device
            public uint LocId;
            //     The device serial number
            public string SerialNumber;
            //     The device description
            public string Description;
            //     The device handle. This value is not used externally and is provided for information
            //     only. If the device is not open, this value is 0.
            public IntPtr ftHandle;
        }
        #endregion


        #region LIBFT4222 Function
        const String LibFT4222Name="LibFT4222-64.dll";

        /* chip function */
        [DllImport(LibFT4222Name)]
        public static extern FT4222_STATUS FT4222_UnInitialize(IntPtr ftHandle);
        [DllImport(LibFT4222Name)]
        public static extern FT4222_STATUS FT4222_SetClock(IntPtr ftHandle, FT4222_ClockRate clk);

        [DllImport(LibFT4222Name)]
        public static extern FT4222_STATUS FT4222_GetClock(IntPtr ftHandle, out FT4222_ClockRate clk);

        [DllImport(LibFT4222Name)]
        public static extern FT4222_STATUS FT4222_SetWakeUpInterrupt(IntPtr ftHandle, bool enable);

        [DllImport(LibFT4222Name)]
        public static extern FT4222_STATUS FT4222_SetInterruptTrigger(IntPtr ftHandle, GPIO_Trigger trigger);

        [DllImport(LibFT4222Name)]
        public static extern FT4222_STATUS FT4222_SetSuspendOut(IntPtr ftHandle, bool enable);

        [DllImport(LibFT4222Name)]
        public static extern FT4222_STATUS FT4222_GetVersion(IntPtr ftHandle, out FT4222_Version pVersion);

        [DllImport(LibFT4222Name)]
        public static extern FT4222_STATUS FT4222_GetChipMode(IntPtr ftHandle, out byte pChipMode);

        [DllImport(LibFT4222Name)]
        public static extern FT4222_STATUS FT4222_ChipReset(IntPtr ftHandle);


        /* SPI functions */
        [DllImport(LibFT4222Name)]
        public static extern FT4222_STATUS FT4222_SPIMaster_Init(IntPtr ftHandle, FT4222_SPIMode ioLine, FT4222_SPIClock clock, FT4222_SPICPOL cpol, FT4222_SPICPHA cpha, Byte ssoMap);

        [DllImport(LibFT4222Name)]
        public static extern FT4222_STATUS FT4222_SPIMaster_SetLines(IntPtr ftHandle, FT4222_SPIMode spiMode);

        [DllImport(LibFT4222Name)]
        public static extern FT4222_STATUS FT4222_SPIMaster_SingleReadWrite(IntPtr ftHandle, [In, Out] byte[] readBuffer, byte[] writeBuffer, UInt16 bufferSize, out UInt16 sizeTransferred, bool isEndTransaction);
        
        [DllImport(LibFT4222Name)]
        public static extern FT4222_STATUS FT4222_SPIMaster_MultiReadWrite(IntPtr ftHandle, [In, Out] byte[] readBuffer, byte[] writeBuffer, byte singleWriteBytes, UInt16 multiWriteBytes, UInt16 multiReadBytes, out UInt32 sizeOfRead);

        [DllImport(LibFT4222Name)]
        public static extern FT4222_STATUS FT4222_SPISlave_InitEx(IntPtr ftHandle, SPI_SlaveProtocol protocolOpt);
        [DllImport(LibFT4222Name)]
        public static extern FT4222_STATUS FT4222_SPISlave_SetMode(IntPtr ftHandle, FT4222_SPICPOL cpol, FT4222_SPICPHA cpha);
        [DllImport(LibFT4222Name)]
        public static extern FT4222_STATUS FT4222_SPIMaster_SetCS(IntPtr ftHandle, SPI_ChipSelect cs);
        [DllImport(LibFT4222Name)]
        public static extern FT4222_STATUS FT4222_SPISlave_GetRxStatus(IntPtr ftHandle, out UInt16 pRxSize);
        [DllImport(LibFT4222Name)]
        public static extern FT4222_STATUS FT4222_SPISlave_Read(IntPtr ftHandle, [In, Out] byte[] buffer, UInt16 bufferSize, out UInt16 sizeOfRead);
        [DllImport(LibFT4222Name)]
        public static extern FT4222_STATUS FT4222_SPISlave_Write(IntPtr ftHandle, byte[] buffer, UInt16 bufferSize, out UInt16 sizeTransferred);
        [DllImport(LibFT4222Name)]
        public static extern FT4222_STATUS FT4222_SPI_SetDrivingStrength(IntPtr ftHandle, SPI_DrivingStrength clkStrength, SPI_DrivingStrength ioStrength, SPI_DrivingStrength ssoStregth);
        [DllImport(LibFT4222Name)]
        public static extern FT4222_STATUS FT4222_SPI_ResetTransaction(IntPtr ftHandle, byte spiIdx);
        [DllImport(LibFT4222Name)]
        public static extern FT4222_STATUS FT4222_SPI_Reset(IntPtr ftHandle);

        /* I2C functions */
        [DllImport(LibFT4222Name)]
        public static extern FT4222_STATUS FT4222_I2CMaster_Init(IntPtr ftHandle, UInt32 kbps);
        [DllImport(LibFT4222Name)]
        public static extern FT4222_STATUS FT4222_I2CMaster_ReadEx(IntPtr ftHandle, UInt16 deviceAddress, I2C_MasterFlag flag, [In, Out] byte[] buffer, UInt16 bufferSize, out UInt16 sizeTransferred);
        [DllImport(LibFT4222Name)]
        public static extern FT4222_STATUS FT4222_I2CMaster_WriteEx(IntPtr ftHandle, UInt16 deviceAddress, I2C_MasterFlag flag, [In] byte[] buffer, UInt16 bufferSize, out UInt16 sizeTransferred);
        [DllImport(LibFT4222Name)]
        public static extern FT4222_STATUS FT4222_I2CMaster_Reset(IntPtr ftHandle);
        [DllImport(LibFT4222Name)]
        public static extern FT4222_STATUS FT4222_I2CMaster_GetStatus(IntPtr ftHandle, out byte controllerStatus);
        [DllImport(LibFT4222Name)]
        public static extern FT4222_STATUS FT4222_I2CMaster_ResetBus(IntPtr ftHandle);

        [DllImport(LibFT4222Name)]
        public static extern FT4222_STATUS FT4222_I2CSlave_Init(IntPtr ftHandle);
        [DllImport(LibFT4222Name)]
        public static extern FT4222_STATUS FT4222_I2CSlave_Reset(IntPtr ftHandle);
        [DllImport(LibFT4222Name)]
        public static extern FT4222_STATUS FT4222_I2CSlave_GetAddress(IntPtr ftHandle, out byte addr);
        [DllImport(LibFT4222Name)]
        public static extern FT4222_STATUS FT4222_I2CSlave_SetAddress(IntPtr ftHandle, byte addr);
        [DllImport(LibFT4222Name)]
        public static extern FT4222_STATUS FT4222_I2CSlave_GetRxStatus(IntPtr ftHandle, out UInt16 pRxSize);
        [DllImport(LibFT4222Name)]
        public static extern FT4222_STATUS FT4222_I2CSlave_Read(IntPtr ftHandle, [In, Out]byte[] buffer, UInt16 bufferSize, out UInt16 sizeTransferred);
        [DllImport(LibFT4222Name)]
        public static extern FT4222_STATUS FT4222_I2CSlave_Write(IntPtr ftHandle, byte[] buffer, UInt16 bufferSize, out UInt16 sizeTransferred);
        [DllImport(LibFT4222Name)]
        public static extern FT4222_STATUS FT4222_I2CSlave_SetClockStretch(IntPtr ftHandle, bool enable);
        [DllImport(LibFT4222Name)]
        public static extern FT4222_STATUS FT4222_I2CSlave_SetRespWord(IntPtr ftHandle, byte responseWord);


        /* GPIO functions */
        [DllImport(LibFT4222Name)]
        public static extern FT4222_STATUS FT4222_GPIO_Init(IntPtr ftHandle, GPIO_Dir[] gpioDir);
        [DllImport(LibFT4222Name)]
        public static extern FT4222_STATUS FT4222_GPIO_Read(IntPtr ftHandle, GPIO_Port portNum, out bool value);
        [DllImport(LibFT4222Name)]
        public static extern FT4222_STATUS FT4222_GPIO_Write(IntPtr ftHandle, GPIO_Port portNum, bool bValue);
        [DllImport(LibFT4222Name)]
        public static extern FT4222_STATUS FT4222_GPIO_SetInputTrigger(IntPtr ftHandle, GPIO_Port portNum, GPIO_Trigger trigger);
        [DllImport(LibFT4222Name)]
        public static extern FT4222_STATUS FT4222_GPIO_GetTriggerStatus(IntPtr ftHandle, GPIO_Port portNum, out UInt16 queueSize);
        [DllImport(LibFT4222Name)]
        public static extern FT4222_STATUS FT4222_GPIO_ReadTriggerQueue(IntPtr ftHandle, GPIO_Port portNum, [In, Out] GPIO_Trigger[] events, UInt16 readSize, out UInt16 sizeofRead);
        [DllImport(LibFT4222Name)]
        public static extern FT4222_STATUS FT4222_GPIO_SetWaveFormMode(IntPtr ftHandle, bool enable);


        // FT4222 Device status
        public enum FT4222_STATUS
        {
            FT4222_OK,
            FT4222_INVALID_HANDLE,
            FT4222_DEVICE_NOT_FOUND,
            FT4222_DEVICE_NOT_OPENED,
            FT4222_IO_ERROR,
            FT4222_INSUFFICIENT_RESOURCES,
            FT4222_INVALID_PARAMETER,
            FT4222_INVALID_BAUD_RATE,
            FT4222_DEVICE_NOT_OPENED_FOR_ERASE,
            FT4222_DEVICE_NOT_OPENED_FOR_WRITE,
            FT4222_FAILED_TO_WRITE_DEVICE,
            FT4222_EEPROM_READ_FAILED,
            FT4222_EEPROM_WRITE_FAILED,
            FT4222_EEPROM_ERASE_FAILED,
            FT4222_EEPROM_NOT_PRESENT,
            FT4222_EEPROM_NOT_PROGRAMMED,
            FT4222_INVALID_ARGS,
            FT4222_NOT_SUPPORTED,
            FT4222_OTHER_ERROR,
            FT4222_DEVICE_LIST_NOT_READY,

            FT4222_DEVICE_NOT_SUPPORTED = 1000,        // FT_STATUS extending message
            FT4222_CLK_NOT_SUPPORTED,     // spi master do not support 80MHz/CLK_2
            FT4222_VENDER_CMD_NOT_SUPPORTED,
            FT4222_IS_NOT_SPI_MODE,
            FT4222_IS_NOT_I2C_MODE,
            FT4222_IS_NOT_SPI_SINGLE_MODE,
            FT4222_IS_NOT_SPI_MULTI_MODE,
            FT4222_WRONG_I2C_ADDR,
            FT4222_INVAILD_FUNCTION,
            FT4222_INVALID_POINTER,
            FT4222_EXCEEDED_MAX_TRANSFER_SIZE,
            FT4222_FAILED_TO_READ_DEVICE,
            FT4222_I2C_NOT_SUPPORTED_IN_THIS_MODE,
            FT4222_GPIO_NOT_SUPPORTED_IN_THIS_MODE,
            FT4222_GPIO_EXCEEDED_MAX_PORTNUM,
            FT4222_GPIO_WRITE_NOT_SUPPORTED,
            FT4222_GPIO_PULLUP_INVALID_IN_INPUTMODE,
            FT4222_GPIO_PULLDOWN_INVALID_IN_INPUTMODE,
            FT4222_GPIO_OPENDRAIN_INVALID_IN_OUTPUTMODE,
            FT4222_INTERRUPT_NOT_SUPPORTED,
            FT4222_GPIO_INPUT_NOT_SUPPORTED,
            FT4222_EVENT_NOT_SUPPORTED,
        };

        public enum FT4222_ClockRate
        {
            SYS_CLK_60 = 0,
            SYS_CLK_24,
            SYS_CLK_48,
            SYS_CLK_80,
        };

        public enum FT4222_SPIMode
        {
            SPI_IO_NONE = 0,
            SPI_IO_SINGLE = 1,
            SPI_IO_DUAL = 2,
            SPI_IO_QUAD = 4,
        };

        public enum FT4222_SPIClock
        {
            CLK_NONE = 0,
            CLK_DIV_2,      // 1/2   System Clock
            CLK_DIV_4,      // 1/4   System Clock
            CLK_DIV_8,      // 1/8   System Clock
            CLK_DIV_16,     // 1/16  System Clock
            CLK_DIV_32,     // 1/32  System Clock
            CLK_DIV_64,     // 1/64  System Clock
            CLK_DIV_128,    // 1/128 System Clock
            CLK_DIV_256,    // 1/256 System Clock
            CLK_DIV_512,    // 1/512 System Clock
        };

        public enum FT4222_SPICPOL
        {
            CLK_IDLE_LOW = 0,
            CLK_IDLE_HIGH = 1,
        };

        public enum FT4222_SPICPHA
        {
            CLK_LEADING = 0,
            CLK_TRAILING = 1,
        };

        public enum SPI_DrivingStrength
        {
            DS_4MA = 0,
            DS_8MA,
            DS_12MA,
            DS_16MA,
        };

        public enum SPI_ChipSelect
        {
            CS_ACTIVE_LOW = 0,
            CS_ACTIVE_HIGH,
        };

        public enum GPIO_Port
        {
            GPIO_PORT0 = 0,
            GPIO_PORT1,
            GPIO_PORT2,
            GPIO_PORT3
        };

        public enum GPIO_Dir
        {
            GPIO_OUTPUT = 0,
            GPIO_INPUT,
        };

        public enum GPIO_Trigger
        {
            GPIO_TRIGGER_RISING = 0x01,
            GPIO_TRIGGER_FALLING = 0x02,
            GPIO_TRIGGER_LEVEL_HIGH = 0x04,
            GPIO_TRIGGER_LEVEL_LOW = 0X08
        };

        public enum GPIO_Output
        {
            GPIO_OUTPUT_LOW,
            GPIO_OUTPUT_HIGH
        };

        public enum I2C_MasterFlag
        {
            NONE = 0x80,
            START = 0x02,
            Repeated_START = 0x03,     // Repeated_START will not send master code in HS mode
            STOP = 0x04,
            START_AND_STOP = 0x06,      // START condition followed by SEND and STOP condition
        };

        public enum SPI_SlaveProtocol
        {
            SPI_SLAVE_WITH_PROTOCOL = 0,
            SPI_SLAVE_NO_PROTOCOL,
            SPI_SLAVE_NO_ACK,
        };

        public struct FT4222_Version
        {
            public UInt32 chipVersion;
            public UInt32 dllVersion;
        }
        #endregion


        public static readonly Dictionary<uint, char> FT4222_VersionMap = new Dictionary<uint, char>
        {
            { 0x42220100, 'A' },
            { 0x42220200, 'B' },
            { 0x42220300, 'C' },
            { 0x42220400, 'D' }
        };

        public enum SPI_Protocol_Index
        {
            SyncWord = 0,
            Command = 1,
            SerialNum = 2,
            DataSize = 3,
            Data = 5,
            CheckSum = 5
        };

        public static readonly byte FT4222_SPI_PROTOCOL_SLAVE_SYNC_WORD = 0x5A;
        public static readonly byte FT4222_SPI_PROTOCOL_MASTER_TRANSFER = 0x80;
        public static readonly byte FT4222_SPI_PROTOCOL_SLAVE_TRANSFER = 0x81;
        public static readonly byte FT4222_SPI_PROTOCOL_SHORT_MASTER_TRANSFER = 0x82;
        public static readonly byte FT4222_SPI_PROTOCOL_SHORT_SLAVE_TRANSFER = 0x83;
        public static readonly byte FT4222_SPI_PROTOCOL_ACK = 0x84;
        public static readonly byte FT4222_SPI_PROTOCOL_SLAVE_HEADER_SIZE = 7;

        public static int FT4222_GetInterfaceNum(byte chipMode)
        {
            switch (chipMode)
            {
                case 0:
                    return 2;
                case 1: 
                case 2: 
                    return 4;
                case 3: 
                    return 1;
                default:
                    return 0;
            }
        }

        public static FT4222_STATUS FT4222_GetLibVersion(IntPtr ftHandle,out uint d2xxDriverVersion, out uint d2xxLibVersion, out FT4222_Version ft4222Version)
        {
            FT4222_STATUS ft4222Status = 0;
            FT_STATUS ftStatus = 0;
            d2xxDriverVersion = new uint();
            d2xxLibVersion = new uint();
            ftStatus = FT_GetDriverVersion(ftHandle, ref d2xxDriverVersion);
            if (ftStatus != FT_STATUS.FT_OK)
            {
                ft4222Status = FT4222_STATUS.FT4222_OTHER_ERROR;
            }
            ftStatus = FT_GetLibraryVersion(ref d2xxLibVersion);
            if (ftStatus != FT_STATUS.FT_OK)
            {
                ft4222Status = FT4222_STATUS.FT4222_OTHER_ERROR;
            }
            ft4222Version = new FT4222_Version();
            ft4222Status = FT4222_GetVersion(ftHandle, out ft4222Version);
            if (ftStatus != FT_STATUS.FT_OK)
            {
                ft4222Status = FT4222_STATUS.FT4222_OTHER_ERROR;
            }
            return ft4222Status;
        }

        public static Int32 FT4222_GetDeviceList(ref List <FT_DEVICE_INFO_NODE> devInfoList)
        {
            FT_STATUS ftStatus = 0;
            UInt32 numOfDevices = 0;
            devInfoList.Clear();
            ftStatus = FT_CreateDeviceInfoList(ref numOfDevices);
            for (uint i=0; i<numOfDevices; i++)
            {
                FT_DEVICE_INFO_NODE devInfo = new FT_DEVICE_INFO_NODE();
                byte[] sernum = new byte[16];
                byte[] desc = new byte[64];
                ftStatus = FT_GetDeviceInfoDetail(i, ref devInfo.Flags, ref devInfo.Type, ref devInfo.ID, ref devInfo.LocId,
                                            sernum, desc, ref devInfo.ftHandle);
                devInfo.SerialNumber = Encoding.ASCII.GetString(sernum, 0, 16);
                devInfo.Description = Encoding.ASCII.GetString(desc, 0, 64);
                devInfo.SerialNumber = devInfo.SerialNumber.Substring(0, devInfo.SerialNumber.IndexOf("\0"));
                devInfo.Description = devInfo.Description.Substring(0, devInfo.Description.IndexOf("\0"));
                if ( (devInfo.Description != "") && (devInfo.LocId != 0))
                {
                    devInfoList.Add(devInfo);
                }
            }
            return devInfoList.Count;
        }

        public static FT4222_STATUS FT4222_OpenByLocation(ref IntPtr ftHandle, UInt32 location)
        {
            FT4222_STATUS ft4222Status = 0;
            FT_STATUS ftStatus = 0;

            ftStatus = FT_OpenEx(location, FT_OPEN_BY_LOCATION, ref ftHandle);
            if (ftStatus != FT_STATUS.FT_OK)
            {
                ftHandle = IntPtr.Zero;
                ft4222Status = FT4222_STATUS.FT4222_DEVICE_NOT_FOUND;
            }
            return ft4222Status;
        }

        public static FT4222_STATUS FT4222_Close(IntPtr ftHandle)
        {
            FT4222_STATUS ft4222Status = 0;
            FT_STATUS ftStatus = 0;

            ftStatus = FT_Close(ftHandle);
            if (ftStatus != FT_STATUS.FT_OK)
            {
                ft4222Status = FT4222_STATUS.FT4222_DEVICE_NOT_FOUND;
            }
            return ft4222Status;
        }

        #region SPI Function
        public static UInt32 FT4222_SPI_Get_Real_Speed(FT4222_ClockRate sys_clk, FT4222_SPIClock spi_clk_div)
        {
            UInt32[] ft4222h_sys_clk_freq_mhz = { 60, 24, 48, 80 };
            UInt32[] ft4222h_spi_clk_divider = { 0, 2, 4, 8, 16, 32, 64, 128, 256, 512 };
            UInt32 spi_clk = 0xFFFFFFFF;
            //printk("sys_clk:%d, clk_div:%d\n", sys_clk, spi_clk_div);
            if ((sys_clk <= FT4222_ClockRate.SYS_CLK_80) && (spi_clk_div >= FT4222_SPIClock.CLK_DIV_2) && (spi_clk_div <= FT4222_SPIClock.CLK_DIV_512))
            {
                spi_clk = ft4222h_sys_clk_freq_mhz[(int)sys_clk] * 1000 * 1000 / ft4222h_spi_clk_divider[(int)spi_clk_div];
            }
            return spi_clk;
        }

        public static void FT4222_SPI_Find_Clock(UInt32 expect_spi_bps, out FT4222_ClockRate sys_clk, out FT4222_SPIClock spi_clk_div)
        {
            UInt32[] ft4222h_sys_clk_freq_mhz = { 60, 24, 48, 80 };
            UInt32[] ft4222h_spi_clk_divider = { 0, 2, 4, 8, 16, 32, 64, 128, 256, 512 };
            UInt32 real_clk_candidate;
            FT4222_ClockRate sys_clk_index, best_sys_clk_index = FT4222_ClockRate.SYS_CLK_60;
            FT4222_SPIClock clk_div_index, best_div_index = FT4222_SPIClock.CLK_DIV_2;
            long min_diff_clk = 0xFFFFFFFF;
            long clk_diff;

            if (expect_spi_bps >= FT4222_SPI_Get_Real_Speed(FT4222_ClockRate.SYS_CLK_80, FT4222_SPIClock.CLK_DIV_2))
            {
                sys_clk = FT4222_ClockRate.SYS_CLK_80;
                spi_clk_div = FT4222_SPIClock.CLK_DIV_2;
                return;
            }
            if (expect_spi_bps <= FT4222_SPI_Get_Real_Speed(FT4222_ClockRate.SYS_CLK_24, FT4222_SPIClock.CLK_DIV_512))
            {
                sys_clk = FT4222_ClockRate.SYS_CLK_24;
                spi_clk_div = FT4222_SPIClock.CLK_DIV_512;
                return;
            }
            for (sys_clk_index = FT4222_ClockRate.SYS_CLK_60; sys_clk_index <= FT4222_ClockRate.SYS_CLK_80; sys_clk_index++)
            {
                for (clk_div_index = FT4222_SPIClock.CLK_DIV_2; clk_div_index <= FT4222_SPIClock.CLK_DIV_512; clk_div_index++)
                {
                    real_clk_candidate = FT4222_SPI_Get_Real_Speed(sys_clk_index, clk_div_index);
                    clk_diff = Math.Abs(expect_spi_bps - real_clk_candidate);
                    if (clk_diff < min_diff_clk)
                    {
                        min_diff_clk = clk_diff;
                        best_sys_clk_index = sys_clk_index;
                        best_div_index = clk_div_index;
                    }
                }
            }
            sys_clk = best_sys_clk_index;
            spi_clk_div = best_div_index;
            real_clk_candidate = FT4222_SPI_Get_Real_Speed(sys_clk, spi_clk_div);
            clk_diff = Math.Abs(expect_spi_bps - real_clk_candidate);
        }

        public static void FT4222_SPI_Find_Div(UInt32 expect_spi_bps, FT4222_ClockRate sys_clk, out FT4222_SPIClock spi_clk_div)
        {
            UInt32[] ft4222h_sys_clk_freq_mhz = { 60, 24, 48, 80 };
            UInt32[] ft4222h_spi_clk_divider = { 0, 2, 4, 8, 16, 32, 64, 128, 256, 512 };
            UInt32 real_clk_candidate;
            FT4222_SPIClock clk_div_index, best_div_index = FT4222_SPIClock.CLK_DIV_2;
            long min_diff_clk = 0xFFFFFFFF;
            long clk_diff;

            if (expect_spi_bps >= FT4222_SPI_Get_Real_Speed(sys_clk, FT4222_SPIClock.CLK_DIV_2))
            {
                spi_clk_div = FT4222_SPIClock.CLK_DIV_2;
                return;
            }
            if (expect_spi_bps <= FT4222_SPI_Get_Real_Speed(sys_clk, FT4222_SPIClock.CLK_DIV_512))
            {
                spi_clk_div = FT4222_SPIClock.CLK_DIV_512;
                return;
            }
            for (clk_div_index = FT4222_SPIClock.CLK_DIV_2; clk_div_index <= FT4222_SPIClock.CLK_DIV_512; clk_div_index++)
            {
                real_clk_candidate = FT4222_SPI_Get_Real_Speed(sys_clk, clk_div_index);
                clk_diff = Math.Abs(expect_spi_bps - real_clk_candidate);
                if (clk_diff < min_diff_clk)
                {
                    min_diff_clk = clk_diff;
                    best_div_index = clk_div_index;
                }
            }
            spi_clk_div = best_div_index;
            real_clk_candidate = FT4222_SPI_Get_Real_Speed(sys_clk, spi_clk_div);
            clk_diff = Math.Abs(expect_spi_bps - real_clk_candidate);
        }

        private static byte ft4222_SPIMaster_SendId = 0;
        private static byte FT4222_SPIMaster_Get_Seq_Number()
        {
            byte seqNum = ft4222_SPIMaster_SendId;

            if (ft4222_SPIMaster_SendId == 255)
                ft4222_SPIMaster_SendId = 0;
            else
                ft4222_SPIMaster_SendId++;
            return seqNum;
        }

        public static UInt16 FT4222_SPIMaster_Get_CheckSum(byte[] sendBuf)
        {
            UInt32 sum = 0;

            for (int idx = 0; idx < sendBuf.Length; idx++)
            {
                sum += sendBuf[idx];
            }
            return (UInt16)sum;
        }

#if DEBUG
        private static UInt16 FT4222_SPIMaster_Reverse_Byte_Order(UInt16 data)
        {
            return (UInt16)((data << 8) | (data >> 8));
        }
        private static byte[] FT4222_StructToBytes<T>(T str) where T : struct
        {
            int size = Marshal.SizeOf(str);
            byte[] arr = new byte[size];
            IntPtr ptr = Marshal.AllocHGlobal(size);
            try
            {
                Marshal.StructureToPtr(str, ptr, false);
                Marshal.Copy(ptr, arr, 0, size);
            }
            finally
            {
                Marshal.FreeHGlobal(ptr);
            }
            return arr;
        }
#endif

        public static void FT4222_SPIMaster_Protocol_Construct_Packet(out byte[] packetBuf, byte[] dataBuf, out byte serialNum)
        {
            List<byte> packetBufList = new List<byte>();
            UInt16 dataSize = (UInt16)(dataBuf.Length);
            UInt16 checkSum;

            serialNum = FT4222_SPIMaster_Get_Seq_Number();
            packetBufList.Add(FT4222_SPI_PROTOCOL_SLAVE_SYNC_WORD); // add spi slave header
            packetBufList.Add(FT4222_SPI_PROTOCOL_MASTER_TRANSFER);
            packetBufList.Add(serialNum);
            packetBufList.Add((byte)(dataSize >> 8));
            packetBufList.Add((byte)(dataSize));
            packetBufList.AddRange(dataBuf); // add write data
            checkSum = FT4222_SPIMaster_Get_CheckSum(packetBufList.ToArray());
            packetBufList.Add((byte)(checkSum >> 8 )); // add spi slave checksum
            packetBufList.Add((byte)(checkSum));
            packetBuf = packetBufList.ToArray();
        }

        public static bool FT4222_SPIMaster_Protocol_Wait_Sync(IntPtr ftHandle, UInt16 timeoutMs, out string outStr)
        {
            UInt16 sizeTransferred;
            FT4222_STATUS ft4222Status;
            byte[] tempBuf = new byte[1];
            byte[] writeBuf = new byte[0];
            System.Diagnostics.Stopwatch stopwatch = new System.Diagnostics.Stopwatch();

            stopwatch.Start();
            outStr = "";
            while (true)
            {
                ft4222Status = FT4222_SPIMaster_SingleReadWrite(ftHandle, tempBuf, writeBuf, (UInt16)tempBuf.Length, out sizeTransferred, true);
                if (FT4222_STATUS.FT4222_OK != ft4222Status)
                {
                    outStr = "SingleReadWrite Fail, Status: " + ft4222Status;
                    return false;
                }
                if (tempBuf[0] == FT4222_SPI_PROTOCOL_SLAVE_SYNC_WORD) // get sync word 0x5A
                {
                    stopwatch.Stop();
                    break;
                }
                if (stopwatch.ElapsedMilliseconds >= timeoutMs)
                {
                    outStr = "Timeout!";
                    return false;
                }
                Thread.Sleep(10);
            }
            return true;
        }

        public static bool FT4222_SPIMaster_IsValid(UInt32 location, byte chipMode)
        {
            if ((chipMode == 2) || (chipMode == 3)) 
            {
                return true;
            }
            if (chipMode == 0)
            {
                if ((location & 0x000F) == 1) // interface 0
                {
                    return true;
                }
            }
            if (chipMode == 1)
            {
                if ((location & 0x000F) < 4) // interface 0~3
                {
                    return true;
                }
            }
            return false;
        }

        public static bool FT4222_SPISlave_IsValid(UInt32 location, byte chipMode)
        {
            if (chipMode == 3)
            {
                return true;
            }
            if (chipMode == 0)
            {
                if ((location & 0x000F) == 1) // interface 0
                {
                    return true;
                }
            }
            return false;
        }
        #endregion

        #region I2C Function
        public static UInt32 FT4222_I2C_GET_REAL_CLOCK(FT4222_ClockRate sysClk, byte i2cMtp, byte sclHp)
        {
            if ((int)sysClk > (int)FT4222_ClockRate.SYS_CLK_80)
            {
                return 0;
            }

            UInt32[] ft4222h_sys_clk_freq_mhz = { 60, 24, 48, 80 };
            // i2c_clk = sys_clk / (2 * (SCL_LP+SCL_HP) * (1+mtp))
            byte sclLp = 2;
            UInt32 i2cClk = (1000 * ft4222h_sys_clk_freq_mhz[(int)sysClk]) / (UInt32)(2 * (sclLp + sclHp) * (1 + i2cMtp));
            return i2cClk;
        }

        public static void FT4222_I2C_FIND_CLK(UInt32 expectI2cKbps, out FT4222_ClockRate sysClk, out byte i2cMtp)
        {
            UInt32 realClk, clkDiff;
            byte sclHp = 2, bestMtpIndex = 74;
            UInt32 minDiffClk = 0xFFFFFFFF;
            FT4222_ClockRate bestSysClkIndex = FT4222_ClockRate.SYS_CLK_60;

            // FT4222 i2c kbps ranges from 60 Kbps to 3400 Kbps
            if (expectI2cKbps > 3400)
            {
                expectI2cKbps = 3400;
            }
            if (expectI2cKbps < 60)
            {
                expectI2cKbps = 60;
            }
            if (expectI2cKbps > 400)
            {
                sclHp = 1;
            }
            FT4222_ClockRate sysClkEndIndex = FT4222_ClockRate.SYS_CLK_60;// (uint)FT4222_ClockRate.SYS_CLK_80;
            for (FT4222_ClockRate sysClkIndex = FT4222_ClockRate.SYS_CLK_60; sysClkIndex <= sysClkEndIndex; sysClkIndex++)
            {
                for (byte i2cMtpIndex = 1; i2cMtpIndex <= 0x7F; i2cMtpIndex++)
                {
                    realClk = FT4222_I2C_GET_REAL_CLOCK(sysClkIndex, i2cMtpIndex, sclHp);
                    clkDiff = (uint)Math.Abs((int)expectI2cKbps - (int)realClk);
                    if (clkDiff < minDiffClk)
                    {
                        minDiffClk = clkDiff;
                        bestSysClkIndex = sysClkIndex;
                        bestMtpIndex = i2cMtpIndex;
                    }
                }
            }
            sysClk = bestSysClkIndex;
            i2cMtp = bestMtpIndex;
            realClk = FT4222_I2C_GET_REAL_CLOCK(sysClk, i2cMtp, sclHp);
            clkDiff = (uint)Math.Abs((int)expectI2cKbps - (int)realClk);
        }

        public static void FT4222_I2C_FIND_Mtp(UInt32 expectI2cKbps, FT4222_ClockRate sysClk, out byte i2cMtp, out byte sclHp)
        {
            UInt32 realClk, clkDiff;
            byte bestMtpIndex = 74;
            UInt32 minDiffClk = 0xFFFFFFFF;

            // FT4222 i2c kbps ranges from 60 Kbps to 3400 Kbps
            sclHp = 2;
            if (expectI2cKbps > 3400)
            {
                expectI2cKbps = 3400;
            }
            if (expectI2cKbps < 60)
            {
                expectI2cKbps = 60;
            }
            if (expectI2cKbps > 400)
            {
                sclHp = 1;
            }
            for (byte i2cMtpIndex = 1; i2cMtpIndex <= 0x7F; i2cMtpIndex++)
            {
                realClk = FT4222_I2C_GET_REAL_CLOCK(sysClk, i2cMtpIndex, sclHp);
                clkDiff = (uint)Math.Abs((int)expectI2cKbps - (int)realClk);
                if (clkDiff < minDiffClk)
                {
                    minDiffClk = clkDiff;
                    bestMtpIndex = i2cMtpIndex;
                }
            }
            i2cMtp = bestMtpIndex;
            realClk = FT4222_I2C_GET_REAL_CLOCK(sysClk, i2cMtp, sclHp);
            clkDiff = (uint)Math.Abs((int)expectI2cKbps - (int)realClk);
        }

        public static bool FT4222_I2C_IsValid(UInt32 location, byte chipMode)
        {
            if (chipMode == 3)
            {
                return true;
            }
            if (chipMode == 0)
            {
                if ((location & 0x000F) == 1) // interface 0
                {
                    return true;
                }
            }
            return false;
        }

        public static bool FT4222_I2C_IsControllerBusy(byte status)
        {
            return (status & 0x01) != 0;
        }

        public static bool FT4222_I2C_IsError(byte status)
        {
            return (status & 0x02) != 0;
        }

        public static bool FT4222_I2C_IsAddressNack(byte status)
        {
            return (status & 0x04) != 0;
        }

        public static bool FT4222_I2C_IsDataNack(byte status)
        {
            return (status & 0x08) != 0;
        }

        public static bool FT4222_I2C_IsArbLost(byte status)
        {
            return (status & 0x10) != 0;
        }

        public static bool FT4222_I2C_IsIdle(byte status)
        {
            return (status & 0x20) != 0;
        }

        public static bool FT4222_I2C_IsBusBusy(byte status)
        {
            return (status & 0x40) != 0;
        }
        #endregion

        #region GPIO Function
        public static bool FT4222_GPIO_IsValid(UInt32 location, byte chipMode)
        {
            if (chipMode == 0)
            {
                if ((location & 0x000F) == 2) // interface 1
                {
                    return true;
                }
            }
            if (chipMode == 1)
            {
                if ((location & 0x000F) == 4) // interface 4
                {
                    return true;
                }
            }
            return false;
        }

        public static FT4222_STATUS FT4222_GPIO_Get_Wave_TimeInterval(IntPtr ftHandle, out double timeInterval, string slaveStr)
        {
            FT4222_STATUS ft4222Status = 0;
            double[] ft4222_mode0_time_interval = { 10.0 / 488.0, 10.0 / 193.0, 10.0 / 389.0, 10.0 / 651.0 }; //might need fine-tune
            double[] ft4222_mode1_time_interval = { 10.0 / 174, 10.0 / 69, 10.0 / 139, 10.0 / 232 }; //might need fine-tune
            double ft4222_mode0_spislave = 10.0 / 889.0; //might need fine-tune
            double ft4222_mode0_i2cmaster = 10.0 / 440.0; //might need fine-tune
            double ft4222_mode0_i2cslave = 10.0 / 483.0; //might need fine-tune
            timeInterval = 1;
            FT4222_ClockRate clk;
            ft4222Status = FT4222_GetClock(ftHandle, out clk);
            if (ft4222Status != FT4222_STATUS.FT4222_OK)
            {
                return ft4222Status;
            }
            byte pChipMode;
            ft4222Status = FT4222_GetChipMode(ftHandle, out pChipMode);
            if (ft4222Status != FT4222_STATUS.FT4222_OK)
            {
                return ft4222Status;
            }
            if (pChipMode == 0)
            {
                if (slaveStr == "SPIS")
                    timeInterval = ft4222_mode0_spislave;
                else if (slaveStr == "I2CM")
                    timeInterval = ft4222_mode0_i2cmaster;
                else if (slaveStr == "I2CS")
                    timeInterval = ft4222_mode0_i2cslave;
                else
                    timeInterval = ft4222_mode0_time_interval[(int)clk];
            }
            else if (pChipMode == 1)
            {
                timeInterval = ft4222_mode1_time_interval[(int)clk];
            }
            else
            {
                ft4222Status = FT4222_STATUS.FT4222_NOT_SUPPORTED;
            }
            return ft4222Status;
        }

        public static bool FT4222_GPIO_WAVE_IS_PWM(byte[] waveBuf, double timeInterval, out double freq, out double duty)
        {
            List<int> waveH = new List<int>();
            List<int> waveL = new List<int>();
            byte currentValue = waveBuf[0];
            int count = 1;
            int maxDiff = 5;
            bool isPWM = false;
            freq = 0;
            duty = 0;
            for (int i = 1; i < waveBuf.Length; i++)
            {
                if (currentValue == waveBuf[i])
                {
                    count++;
                    continue;
                }
                if ((count > 10) && (currentValue == 4)) //High
                {
                    waveH.Add(count);
                }
                if ((count > 10) && (currentValue == 8)) //Low
                {
                    waveL.Add(count);
                }
                currentValue = waveBuf[i];
                count = 1;
            }
            if (!waveH.Any() || !waveL.Any())
            {
                return false;
            }
            if ((waveH.Average() - waveH.Min()) > maxDiff)
            {
                waveH.Remove(waveH.Min());
            }
            if ((waveL.Average() - waveL.Min()) > maxDiff)
            {
                waveL.Remove(waveL.Min());
            }
            if ((waveH.Max() - waveH.Average()) > maxDiff)
            {
                waveH.Remove(waveH.Max());
            }
            if ((waveL.Max() - waveL.Average()) > maxDiff)
            {
                waveL.Remove(waveL.Max());
            }
            if (((waveH.Max() - waveH.Min()) < maxDiff) && ((waveL.Max() - waveL.Min()) < maxDiff))
            {
                isPWM = true;
            }
            freq = 1000.0 / ((waveH.Average() + waveL.Average()) * timeInterval);
            freq = Math.Round(freq, 1);
            duty = ((100.0 * waveH.Average()) / ((waveH.Average() + waveL.Average())));
            duty = Math.Round(duty, 1);
            return isPWM;
        }
        #endregion

        #region Get Library Info
        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr GetModuleHandle(string lpModuleName);

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        private static extern uint GetModuleFileName(IntPtr hModule, StringBuilder lpFilename, int nSize);

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        private static extern IntPtr LoadLibrary(string lpFileName);

        public static FT4222_STATUS FT4222_GetLibPath(out string d2xxLibPath, out string ft4222LibPath)
        {
            FT4222_STATUS ft4222Status = 0;
            int MAX_PATH = 300;
            StringBuilder path = new StringBuilder(MAX_PATH);
            IntPtr hModule;
            uint size = 0;

            d2xxLibPath = "";
            ft4222LibPath = "";
            hModule = LoadLibrary(FTD2XXName);
            if (hModule == IntPtr.Zero)
            {
                ft4222Status = FT4222_STATUS.FT4222_OTHER_ERROR;
            }
            else
            {
                size = GetModuleFileName(hModule, path, path.Capacity);
                if (size > 0)
                {
                    d2xxLibPath = path.ToString();
                }
                else
                {
                    ft4222Status = FT4222_STATUS.FT4222_OTHER_ERROR;
                }
            }
            hModule = LoadLibrary(LibFT4222Name);
            if (hModule == IntPtr.Zero)
            {
                ft4222Status = FT4222_STATUS.FT4222_OTHER_ERROR;
            }
            else
            {
                size = GetModuleFileName(hModule, path, path.Capacity);
                if (size > 0)
                {
                    ft4222LibPath = path.ToString();
                }
                else
                {
                    ft4222Status = FT4222_STATUS.FT4222_OTHER_ERROR;
                }
            }
            return ft4222Status;
        }
        #endregion
    }
}
