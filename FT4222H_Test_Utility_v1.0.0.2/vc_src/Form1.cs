using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.Windows.Forms;
using System.IO;
using System.Runtime.InteropServices;
using static FT4222H_NET.FT4222H;
using System.Reflection;
using System.Globalization;
using System.Security.Cryptography;

namespace csharp_ft4222_tool_gui
{
    public partial class Form1 : Form
    {
        private string DevName = "FT4222H";
        private readonly int ft4222_interface_max = 4;
        private readonly int ft4222_gpio_max = 4;
        private readonly int ft4222_usb_buf_size = 512;
        private readonly byte ft4222_spi_protocol_user_write_req = 0x4a;  //define by user
        private readonly byte ft4222_spi_protocol_user_read_req = 0x4b;  //define by user
        private readonly bool ft4222_spi_protocol_user_req = true;
        private IntPtr[] ftHandle;
        private string logFilePath;
        FT4222_Version ft4222Version;
        private List<FT_DEVICE_INFO_NODE> devInfoList = new List<FT_DEVICE_INFO_NODE>();
        private Dictionary<IntPtr, uint> locidMap = new Dictionary<IntPtr, uint>();
        private System.Windows.Forms.TextBox[] txbGpioReadArray;
        private System.Windows.Forms.TextBox[] txbGpioWriteArray;
        private System.Windows.Forms.ComboBox[] cmbGpioFuncArray;
        private System.Windows.Forms.ComboBox[] cmbGpioTrigConditionArray;
        private int GpioHandleIndex;
        private SPI_DrivingStrength spi_driving;
        private SPI_SlaveProtocol spi_protocol;
        private int dataItemNum;
        private DataTableForms dataform;
        private DataTable ft4222_dt;
        private string[] autoFillCmdLines;
        private Dictionary<string, int> autoFillCmdIndexDic = new Dictionary<string, int>();
        private string autoFillCmdFilePath;
        private waveForm waveform;
        private Dictionary<string, FT4222_ClockRate> sysclkMap = new Dictionary<string, FT4222_ClockRate>();

        public Form1()
        {
            InitializeComponent();
            sysclkMap.Add("60MHz", FT4222_ClockRate.SYS_CLK_60);
            sysclkMap.Add("24MHz", FT4222_ClockRate.SYS_CLK_24);
            sysclkMap.Add("48MHz", FT4222_ClockRate.SYS_CLK_48);
            sysclkMap.Add("80MHz", FT4222_ClockRate.SYS_CLK_80);
            cmbSysClk.SelectedIndex = 2;
            cmbSpiClkDiv.SelectedIndex = 2;
            txbSpiSpeed.Enabled = false;
            cmbI2CMasterClk.SelectedIndex = 1;
            cmbSpiMode.SelectedIndex = 0;
            cmbSpiLineMode.SelectedIndex = 0;
            cmbSpiChipSelect.SelectedIndex = 0;
            cmbSpiProtocol.SelectedIndex = 1;
            btnFt4222CmdSend.Enabled = false;
            btnFt4222Reset.Enabled = false;
            btnGpioUpdate.Enabled = false;
            rdbFunSpiMaster.Checked = true;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string fileVersion = Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyFileVersionAttribute>().Version;
            string timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
            logFilePath = $"{DevName}_{timestamp}.log";
#if DEBUG
            this.Text += " v" + fileVersion + " Debug";
#else
            this.Text += " v" + fileVersion;
#endif
            ShowLog(this.Text + " start");
            string d2xxLibPath;
            string ft4222LibPath;
            FT4222_GetLibPath(out d2xxLibPath, out ft4222LibPath);
            if (d2xxLibPath != "")
                ShowLog("D2XX: " + d2xxLibPath);
            ShowLog("FT4222: " + ft4222LibPath);
            ftHandle = new IntPtr[ft4222_interface_max];
            cmbGpioFuncArray = new System.Windows.Forms.ComboBox[] { cmbGpio0Func, cmbGpio1Func, cmbGpio2Func, cmbGpio3Func };
            cmbGpioTrigConditionArray = new System.Windows.Forms.ComboBox[] { cmbGpio0TrigCondition, cmbGpio1TrigCondition, cmbGpio2TrigCondition, cmbGpio3TrigCondition };
            txbGpioReadArray = new System.Windows.Forms.TextBox[] { txbGpio0Read, txbGpio1Read, txbGpio2Read, txbGpio3Read };
            txbGpioWriteArray = new System.Windows.Forms.TextBox[] { txbGpio0Write, txbGpio1Write, txbGpio2Write, txbGpio3Write };
            GpioHandleIndex = 0;
            spi_driving = SPI_DrivingStrength.DS_8MA;
            autoFillCmdFilePath = "ft4222_cmd_list.csv";
            btnUsbRefresh.PerformClick();
            if (ft4222LibPath == "")
            {
                ShowErrorBox("Get LibFT4222H DLL fail! Path is NULL");
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            btnFt4222Disconnect.Enabled = true;
            btnFt4222Disconnect.PerformClick();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                if (btnFt4222Disconnect.Enabled)
                {
                    FT4222_ClockRate clk;
                    FT4222_STATUS ftStatus = FT4222_GetClock(ftHandle[0], out clk);
                    if (ftStatus != FT4222_STATUS.FT4222_OK)
                    {
                        btnFt4222Disconnect.PerformClick();
                        ShowErrorBox("FT4222 is disconnected");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowErrorBox($"Timer Error: {ex.Message}");
            }
        }

        #region Show Group
        private void ShowLog(string textLog)
        {
            string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
            string logMessage = $"[{timestamp}] : {textLog}";
            listBox1.Items.Add(logMessage);
            if (listBox1.Items.Count > 0)
            {
                listBox1.TopIndex = listBox1.Items.Count - 1;
            }
#if DEBUG
            try
            {
                File.AppendAllText(logFilePath, logMessage + Environment.NewLine);
            }
            catch (Exception ex)
            {
                listBox1.Items.Insert(0, $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")}] log write fail: {ex.Message}");
                MessageBox.Show("Log Write Fail!", "FT4222", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
#endif
        }
        
        private void ShowDebug(string textLog)
        {
#if DEBUG
            ShowLog("Debug: " + textLog);
#endif
        }
        
        private void ShowInfo(string textInfo)
        {
            listBox2.Items.Add(textInfo);
            ShowLog("Add Info: " + textInfo);
        }

        private void ShowErrorBox(string textErr)
        {
            ShowLog("ErrorBox: " + textErr);
            MessageBox.Show(textErr, DevName, MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
        }

        private void Hex_Dump(byte[] dataBuf, uint length, uint offset)
        {
            string tempRead = "";
            for (int i = 0; i < length; i++)
            {
                tempRead += "  " + dataBuf[i + offset].ToString("X2");
                if ((i % 16) == 15)
                {
                    ShowLog(tempRead);
                    tempRead = "";
                }
            }
            if (tempRead != "")
                ShowLog(tempRead);
        }
        #endregion

        private void btnFt4222Reset_Click(object sender, EventArgs e)
        {
            ShowLog("FT4222 Chip Reset");
            btnFt4222CmdSend.Enabled = false;
            btnFt4222Reset.Enabled = false;
            FT4222_ChipReset(ftHandle[0]);
            Thread.Sleep(2000);
            btnFt4222Disconnect.PerformClick();
        }

        private void btnUsbRefresh_Click(object sender, EventArgs e)
        {
            Int32 devOfNum = FT4222_GetDeviceList(ref devInfoList);
            devInfoList = devInfoList.OrderBy(device => device.LocId).ToList();
            cmbUsbDeviceList.Items.Clear();
            cmbUsbDeviceList.Text = "";
            btnFt4222Connect.Enabled = false;
            for (int i = 0; i < devOfNum; i++)
            {
                string devinfo = "[" + i + "]" + devInfoList[i].Description + ", ";
                devinfo += "VID_PID:" + devInfoList[i].ID.ToString("X") + ", ";
                devinfo += "LocID:" + devInfoList[i].LocId.ToString("X4") + ", ";
                devinfo += "SN:" + devInfoList[i].SerialNumber;
                if (devInfoList[i].ID == 0x0403601c)
                {
                    cmbUsbDeviceList.Items.Add(devinfo);
                    ShowLog("Find USB: " + devinfo);
                }
                else
                {
#if DEBUG
                    cmbUsbDeviceList.Items.Add(devinfo);
                    ShowLog("Find USB: " + devinfo);
#else
                    ShowLog("Skip USB: " + devinfo);
#endif
                }
            }
            if (cmbUsbDeviceList.Items.Count > 0)
            {
                cmbUsbDeviceList.SelectedIndex = 0;
                btnFt4222Connect.Enabled = true;
            }
        }
                
        private void btnFt4222Disconnect_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            if (rdbFunSpiMaster.Checked)
            {
                FT4222_SPI_Reset(ftHandle[0]);
            }
            for (int i = 0; i < ft4222_interface_max; i ++  )
            {
                if (ftHandle[i] != IntPtr.Zero)
                {
                    FT4222_UnInitialize(ftHandle[i]);
                    FT4222_Close(ftHandle[i]);
                    ShowDebug("FT4222_Close");
                }
            }
            listBox2.Items.Clear();
            if (dataform!= null)
            {
                dataform.Close();
            }
            groupGpio.Enabled = false;
            groupSpi.Enabled = false;
            groupI2c.Enabled = false;
            groupFunction.Enabled = true;
            cmbUsbDeviceList.Enabled = true;
            btnUsbRefresh.Enabled = true;
            btnFt4222Connect.Enabled = true;
            btnFt4222Disconnect.Enabled = false;
            btnFt4222CmdSend.Enabled = false;
            btnFt4222Reset.Enabled = false;
            btnGpioUpdate.Enabled = false;
            panelGpio0.Enabled = true;
            panelGpio1.Enabled = true;
            cmbAutoFillCmd.SelectedIndex = -1;
            cmbAutoFillCmd.Enabled = false;
            labGpio0.Text = "Pin13: GPIO0/SS1O/SCL";
            labGpio1.Text = "Pin14: GPIO1/SS2O/SDA";
            labGpio2.Text = "Pin15: GPIO2/SS3O/SUSPOUT";
            labGpio3.Text = "Pin16: GPIO3/WAKE_INT/WAVE";
            btnUsbRefresh.PerformClick();
            ShowLog(cmbUsbDeviceList.Text + " is disconnected");
        }

        #region Connect Group
        private void rdbFunSpiMaster_CheckedChanged(object sender, EventArgs e)
        {
            cmbSysClk.Enabled = true;
            cmbSpiClkDiv.Enabled = true;
            cmbSpiMode.Enabled = true;
            cmbSpiProtocol.Enabled = true;
            cmbSpiChipSelect.Enabled = true;
            cmbI2CMasterClk.Enabled = false;
            txbI2cSlaveAddr.Enabled = false;
        }

        private void rdbFunSpiSlave_CheckedChanged(object sender, EventArgs e)
        {
            cmbSpiClkDiv.SelectedIndex = 2;
            cmbSysClk.SelectedIndex = 3;
            cmbSysClk.Enabled = true;
            cmbSpiClkDiv.Enabled = false;
            cmbSpiMode.Enabled = true;
            cmbSpiProtocol.Enabled = true;
            cmbSpiChipSelect.Enabled = false;
            cmbI2CMasterClk.Enabled = false;
            txbI2cSlaveAddr.Enabled = false;
        }

        private void rdbFunI2cMaster_CheckedChanged(object sender, EventArgs e)
        {
            cmbSysClk.SelectedIndex = 2;
            cmbSysClk.Enabled = false;
            cmbSpiClkDiv.Enabled = false;
            cmbSpiMode.Enabled = false;
            cmbSpiProtocol.Enabled = false;
            cmbSpiChipSelect.Enabled = false;
            cmbI2CMasterClk.Enabled = true;
            txbI2cSlaveAddr.Enabled = false;
        }

        private void rdbFunI2cSlave_CheckedChanged(object sender, EventArgs e)
        {
            cmbSysClk.SelectedIndex = 2;
            cmbSysClk.Enabled = false;
            cmbSpiClkDiv.Enabled = false;
            cmbSpiMode.Enabled = false;
            cmbSpiProtocol.Enabled = false;
            cmbSpiChipSelect.Enabled = false;
            cmbI2CMasterClk.Enabled = false;
            txbI2cSlaveAddr.Enabled = true;
        }
        private void cmbSpiClkDiv_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbSpiClkDiv.SelectedIndex == 0)
            {
                txbSpiSpeed.Enabled = true;
            }
            else
            {
                txbSpiSpeed.Enabled = false;
                uint speed = FT4222_SPI_Get_Real_Speed(sysclkMap[cmbSysClk.Text], (FT4222_SPIClock)cmbSpiClkDiv.SelectedIndex);
                txbSpiSpeed.Text = speed.ToString();
            }
        }
        private void cmbSysClk_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbSpiClkDiv.SelectedIndex != 0)
            {
                uint speed = FT4222_SPI_Get_Real_Speed(sysclkMap[cmbSysClk.Text], (FT4222_SPIClock)cmbSpiClkDiv.SelectedIndex);
                txbSpiSpeed.Text = speed.ToString();
            }
        }
        private bool FT4222_Check_SPIMaster()
        {
            FT4222_STATUS ftStatus = 0;
            byte[] readBuf = new byte[1];
            byte[] writeBuf = new byte[] { 0};
            UInt16 sizeTransferred;
            ftStatus = FT4222_SPIMaster_SingleReadWrite(ftHandle[0], readBuf, writeBuf, (UInt16)writeBuf.Length, out sizeTransferred, true);
            if (ftStatus != FT4222_STATUS.FT4222_OK)
            {
                ShowLog("FT4222_Check_SPIMaster Fail: " + ftStatus);
                return false;
            }
            return true;
        }
        private async Task FT4222_Check_SPIMaster_Task(int timeoutMs)
        {
            var cppTask = Task.Run(() =>
            {
                FT4222_Check_SPIMaster();
            });
            var timeoutTask = Task.Delay(timeoutMs);
            var completedTask = await Task.WhenAny(cppTask, timeoutTask);
            if (completedTask == timeoutTask)
            {
                throw new TimeoutException("SPI Master read timed out after " + timeoutMs + "Ms!");
            }
            await cppTask;
        }        
        private bool FT4222_OpenDevice(ref byte chipMode)
        {
            FT4222_STATUS ftStatus = 0;
            uint locid = devInfoList[cmbUsbDeviceList.SelectedIndex].LocId;
            if ((devInfoList[cmbUsbDeviceList.SelectedIndex].LocId & 0xFF00) > 0)
            {
                locid = (devInfoList[cmbUsbDeviceList.SelectedIndex].LocId & 0xFFF0) + 1;
            }
            listBox2.Items.Clear();
            cmbSpiCsNum.Items.Clear();
            locidMap.Clear();
            GpioHandleIndex = 0;
            ftHandle = new IntPtr[ft4222_interface_max];
            ftStatus = FT4222_OpenByLocation(ref ftHandle[0], locid);
            ShowDebug("FT4222_OpenByLocation, Status: " + ftStatus);
            if (ftStatus != FT4222_STATUS.FT4222_OK)
            {
                ShowLog("Open " + locid.ToString("X4") + " NG: " + ftStatus);
                return false;
            }
            locidMap.Add(ftHandle[0], locid);
            cmbSpiCsNum.Items.Add(0);
            cmbSpiCsNum.SelectedIndex = 0;
            uint d2xxDriverVersion;
            uint d2xxLibVersion;
            FT4222_GetLibVersion(ftHandle[0], out d2xxDriverVersion, out d2xxLibVersion, out ft4222Version);
            ShowInfo("D2XX Driver  Ver: " + d2xxDriverVersion.ToString("X8"));
            ShowInfo("D2XX Library Ver: " + d2xxLibVersion.ToString("X8"));
            ShowInfo("FT4222 DLL   Ver: " + ft4222Version.dllVersion.ToString("X8"));
            ShowInfo("FT4222 Chip  Ver: " + ft4222Version.chipVersion.ToString("X8") + "-" + FT4222_VersionMap[ft4222Version.chipVersion]);
            ftStatus = FT4222_GetChipMode(ftHandle[0], out chipMode);
            ShowLog("FT4222 Chip Mode: " + chipMode + ", Support Interface Number: " + FT4222_GetInterfaceNum(chipMode));
            ShowInfo("FT4222 Chip Mode: " + chipMode + ", IF Num: " + FT4222_GetInterfaceNum(chipMode));           
            switch (chipMode)
            {
                case 0:
                    labGpio0.Text = "Pin13: GPIO0/SCL";
                    labGpio1.Text = "Pin14: GPIO1/SDA";
                    labGpio2.Text = "Pin15: GPIO2/SUSPOUT";
                    labGpio3.Text = "Pin16: GPIO3/WAKE_INT/WAVE";
                    break;
                case 1:
                    labGpio0.Text = "Pin13: SS1O";
                    labGpio1.Text = "Pin14: SS2O";
                    labGpio2.Text = "Pin15: GPIO2/SUSPOUT";
                    labGpio3.Text = "Pin16: GPIO3/WAKE_INT/WAVE";
                    break;
                case 2:
                    labGpio0.Text = "Pin13: SS1O";
                    labGpio1.Text = "Pin14: SS2O";
                    labGpio2.Text = "Pin15: SS3O";
                    labGpio3.Text = "Pin16: GPIO3/WAKE_INT/WAVE";
                    break;
                case 3:
                    labGpio0.Text = "Pin13: SCL";
                    labGpio1.Text = "Pin14: SDA";
                    labGpio2.Text = "Pin15: SUSPOUT";
                    labGpio3.Text = "Pin16: GPIO3/WAKE_INT/WAVE";
                    break;
                default:
                    break;
            }
            for (int i = 1; i < FT4222_GetInterfaceNum(chipMode); i++)
            {
                ftStatus = FT4222_OpenByLocation(ref ftHandle[i], ++locid);
                ShowDebug("FT4222_OpenByLocation, Status: " + ftStatus);
                if (ftStatus != FT4222_STATUS.FT4222_OK)
                {
                    for (int j = 0; j < ft4222_interface_max; j++)
                    {
                        if (ftHandle[j] != IntPtr.Zero)
                        {
                            FT4222_Close(ftHandle[j]);
                            ftHandle[j] = IntPtr.Zero;
                        }
                    }
                    ShowLog("Open " + locid.ToString("X4") + " NG: " + ftStatus);
                    return false;
                }
                locidMap.Add(ftHandle[i], locid);
                if (FT4222_GPIO_IsValid(locid, chipMode) == true)
                {
                    GpioHandleIndex = i;
                    if (FT4222_Initial_Gpio() == true)
                    {
                        groupGpio.Enabled = true;
                        btnGpioUpdate.Enabled = true;
                    }
                    else
                    {
                        ShowLog("GPIO initial fail");
                    }
                }
                else
                {
                    cmbSpiCsNum.Items.Add(i);
                }
            }
            return true;
        }

        private bool FT4222_Initial_SPI_Master(byte chipMode)
        {
            FT4222_STATUS ftStatus = 0;
            UInt32 expectSpiBps;
            if (FT4222_SPIMaster_IsValid(locidMap[ftHandle[0]], chipMode) == false)
            {
                string tempStr = "";
                if (chipMode == 0)
                {
                    tempStr = "Chip Mode 0, only interface 0 support SPI!";
                }
                if (chipMode == 1)
                {
                    tempStr = "Chip Mode 0, only interface 0/1/2 support SPI!";
                }
                ShowLog(tempStr);
                return false;
            }
            if (uint.TryParse(txbSpiSpeed.Text, out expectSpiBps))
            {
                FT4222_SPICPOL spicpol = (FT4222_SPICPOL)((cmbSpiMode.SelectedIndex & 0x02) >> 1);
                FT4222_SPICPHA spicpha = (FT4222_SPICPHA)(cmbSpiMode.SelectedIndex & 0x01);
                FT4222_SPIClock spi_clk_div;
                ftStatus = FT4222_SetClock(ftHandle[0], sysclkMap[cmbSysClk.Text]);
                ShowDebug("FT4222_SetClock, Status: " + ftStatus);
                if (ftStatus != FT4222_STATUS.FT4222_OK)
                {
                    ShowLog("Set system clock Fail: " + ftStatus);
                    return false;
                }
                if (cmbSpiClkDiv.Text == "AUTO")
                {
                    FT4222_SPI_Find_Div(expectSpiBps, sysclkMap[cmbSysClk.Text], out spi_clk_div);
                    ShowLog("SPI set CLK DIV to " + spi_clk_div);
                }
                else
                {
                    spi_clk_div = (FT4222_SPIClock)(cmbSpiClkDiv.SelectedIndex);
                }
                cmbSpiLineMode.SelectedIndex = 0;
                ftStatus = FT4222_SPIMaster_Init(ftHandle[0], (FT4222_SPIMode)(cmbSpiLineMode.SelectedIndex + 1), spi_clk_div, spicpol, spicpha, 0x0F);
                ShowDebug("FT4222_SPIMaster_Init, Status: " + ftStatus);
                if (ftStatus != FT4222_STATUS.FT4222_OK)
                {
                    ShowLog("SPI Master Init Fail: " + ftStatus);
                    return false;
                }
                ftStatus = FT4222_SPI_ResetTransaction(ftHandle[0], 0);
                ShowDebug("FT4222_SPI_ResetTransaction, Status: " + ftStatus);
                if (ftStatus != FT4222_STATUS.FT4222_OK)
                {
                    ShowLog("SPI Reset Transaction Fail: " + ftStatus);
                    return false;
                }
                SPI_ChipSelect csSetting = (cmbSpiChipSelect.Text == "High") ? SPI_ChipSelect.CS_ACTIVE_HIGH : SPI_ChipSelect.CS_ACTIVE_LOW;
                ftStatus = FT4222_SPIMaster_SetCS(ftHandle[0], csSetting);
                ShowDebug("FT4222_SPIMaster_SetCS, Status: " + ftStatus);
                if (ftStatus != FT4222_STATUS.FT4222_OK)
                {
                    ShowLog("SPI Set CS Fail: " + ftStatus);
                    return false;
                }
                ftStatus = FT4222_SPI_SetDrivingStrength(ftHandle[0], spi_driving, spi_driving, spi_driving);
                ShowDebug("FT4222_SPI_SetDrivingStrength, Status: " + ftStatus);
                if (ftStatus != FT4222_STATUS.FT4222_OK)
                {
                    ShowLog("SPI Set Driving Strength Fail: " + ftStatus);

                }
                cmbSpiLineMode.SelectedIndex = 0;
                FT4222_ClockRate clk;
                ftStatus = FT4222_GetClock(ftHandle[0], out clk);
                ShowDebug("FT4222_GetClock, Status: " + ftStatus);
                ShowInfo("System Clock: " + clk);
                if (cmbSpiProtocol.SelectedIndex == (int)SPI_SlaveProtocol.SPI_SLAVE_WITH_PROTOCOL)
                {
                    ShowInfo("Function: SPI Master, Protocol");
                    txbSpiMultiWrite.Enabled = false;
                    cmbSpiLineMode.Enabled = false;
                }
                else if (cmbSpiProtocol.SelectedIndex == (int)SPI_SlaveProtocol.SPI_SLAVE_NO_ACK)
                {
                    ShowInfo("Function: SPI Master, ProtocolNoAck");
                    txbSpiMultiWrite.Enabled = false;
                    cmbSpiLineMode.Enabled = false;
                }
                else
                {
                    ShowInfo("Function: SPI Master, NoProtocol");
                    txbSpiMultiWrite.Enabled = true;
                    cmbSpiLineMode.Enabled = true;
                }
                UInt32 realSpiBps = FT4222_SPI_Get_Real_Speed(clk, spi_clk_div);
                if (realSpiBps != expectSpiBps)
                {
                    txbSpiSpeed.BackColor = Color.LightYellow;
                    ShowLog("Invalid SPI speed for the current system clock. Adjusted to the closest available speed");
                }
                else
                {
                    txbSpiSpeed.BackColor = SystemColors.Control;
                }
                ShowInfo("  Clock : " + spi_clk_div + ", " + realSpiBps + "bps");
                ShowInfo("  CPHA: " + spicpha);
                ShowInfo("  CPOL: " + spicpol);
                ShowInfo("  CS Active: " + csSetting);
                groupSpi.Enabled = true;
                cmbSpiCsNum.Enabled = true;
                groupI2c.Enabled = false;
                for (int i = 1; i < cmbSpiCsNum.Items.Count; i++)
                {
                    ftStatus = FT4222_SPIMaster_Init(ftHandle[i], (FT4222_SPIMode)(cmbSpiLineMode.SelectedIndex + 1), spi_clk_div, spicpol, spicpha, 0x0F);
                    ShowDebug("FT4222_SPIMaster_Init, Status: " + ftStatus);
                    if (ftStatus != FT4222_STATUS.FT4222_OK)
                    {
                        ShowLog("SPI Master Init CS" + i + " Fail: " + ftStatus);
                        ftHandle[i] = IntPtr.Zero;
                        return false;
                    }
                    ftStatus = FT4222_SPI_ResetTransaction(ftHandle[0], (byte)i);
                    ShowDebug("FT4222_SPI_ResetTransaction, Status: " + ftStatus);
                    if (ftStatus != FT4222_STATUS.FT4222_OK)
                    {
                        ShowLog("SPI" + i + " Reset Transaction Fail: " + ftStatus);
                        return false;
                    }
                    ftStatus = FT4222_SPIMaster_SetCS(ftHandle[0], csSetting);
                    ShowDebug("FT4222_SPIMaster_SetCS, Status: " + ftStatus);
                    if (ftStatus != FT4222_STATUS.FT4222_OK)
                    {
                        ShowLog("SPI" + i + " Set CS Fail: " + ftStatus);
                        return false;
                    }
                }
            }
            else
            {
                ShowLog("SPI Speed format invalid");
            }
            if (chipMode == 1)
            {
                panelGpio0.Enabled = false;
                panelGpio1.Enabled = false;
            }
            return true;
        }

        private bool FT4222_Initial_SPI_Slave(byte chipMode)
        {
            FT4222_STATUS ftStatus = 0;
            if (FT4222_SPISlave_IsValid(locidMap[ftHandle[0]], chipMode) == false)
            {
                string tempStr;
                if (chipMode == 0)
                {
                    tempStr = "Chip Mode 0, only interface 0 support SPI Slave!";
                }
                else
                {
                    tempStr = "Chip Mode " + chipMode + ", not support SPI Slave!";
                }
                ShowLog(tempStr);
                return false;
            }
            if (cmbSpiProtocol.SelectedIndex == (int)SPI_SlaveProtocol.SPI_SLAVE_WITH_PROTOCOL)
            {
                ftStatus = FT4222_SPISlave_InitEx(ftHandle[0], SPI_SlaveProtocol.SPI_SLAVE_WITH_PROTOCOL);
            }
            else if (cmbSpiProtocol.SelectedIndex == (int)SPI_SlaveProtocol.SPI_SLAVE_NO_ACK)
            {
                ftStatus = FT4222_SPISlave_InitEx(ftHandle[0], SPI_SlaveProtocol.SPI_SLAVE_NO_ACK);
            }
            else
            {
                ftStatus = FT4222_SPISlave_InitEx(ftHandle[0], SPI_SlaveProtocol.SPI_SLAVE_NO_PROTOCOL);
            }
            ShowDebug("FT4222_SPISlave_InitEx, Status: " + ftStatus);
            if (ftStatus != FT4222_STATUS.FT4222_OK)
            {
                ShowLog("SPI Slave Init Fail: " + ftStatus);
                return false;
            }
            ftStatus = FT4222_SetClock(ftHandle[0], sysclkMap[cmbSysClk.Text]);
            ShowDebug("FT4222_SetClock, Status: " + ftStatus);
            if (ftStatus != FT4222_STATUS.FT4222_OK)
            {
                ShowLog("Set system clock Fail: " + ftStatus);
                return false;
            }
            ftStatus = FT4222_SPI_SetDrivingStrength(ftHandle[0], spi_driving, spi_driving, spi_driving);
            ShowDebug("FT4222_SPI_SetDrivingStrength, Status: " + ftStatus);
            if (ftStatus != FT4222_STATUS.FT4222_OK)
            {
                ShowLog("SPI Set Driving Strength Fail: " + ftStatus);

            }
            FT4222_SPICPOL spicpol = (FT4222_SPICPOL)((cmbSpiMode.SelectedIndex & 0x02) >> 1);
            FT4222_SPICPHA spicpha = (FT4222_SPICPHA)(cmbSpiMode.SelectedIndex & 0x01);
            if (cmbSpiMode.SelectedIndex != 0)
            {
                ftStatus = FT4222_SPISlave_SetMode(ftHandle[0], spicpol, spicpha);
                if (ftStatus != FT4222_STATUS.FT4222_OK)
                {
                    ShowLog("SPI Slave Set Mode Fail: " + ftStatus);
                    return false;
                }
            }
            cmbSpiLineMode.SelectedIndex = 0;
            FT4222_ClockRate clk;
            ftStatus = FT4222_GetClock(ftHandle[0], out clk);
            ShowDebug("FT4222_GetClock, Status: " + ftStatus);
            ShowInfo("System Clock: " + clk);
            if (cmbSpiProtocol.SelectedIndex == (int)SPI_SlaveProtocol.SPI_SLAVE_WITH_PROTOCOL)
            {
                ShowInfo("Function: SPI Slave, Protocol");
            }
            else if (cmbSpiProtocol.SelectedIndex == (int)SPI_SlaveProtocol.SPI_SLAVE_NO_ACK)
            {
                ShowInfo("Function: SPI Slave, ProtocolNoAck");
            }
            else
            {
                ShowInfo("Function: SPI Slave, NoProtocol");
            }
            ShowInfo("  Max Speed: 20000000bps");
            ShowInfo("  CPHA: " + spicpha);
            ShowInfo("  CPOL: " + spicpol);
            ShowInfo("  Line Mode: " + cmbSpiLineMode.Text);
            groupSpi.Enabled = true;
            cmbSpiLineMode.Enabled = false;
            cmbSpiCsNum.Enabled = false;
            txbSpiMultiWrite.Enabled = false;
            groupI2c.Enabled = false;
            return true;
        }

        private bool FT4222_Initial_I2C_Master(byte chipMode)
        {
            FT4222_STATUS ftStatus = 0;
            UInt32 expectI2cKbps;
            if (FT4222_I2C_IsValid(locidMap[ftHandle[0]], chipMode) == false)
            {
                string tempStr;
                if (chipMode == 0)
                {
                    tempStr = "Chip Mode 0, only interface 0 support I2C!";
                }
                else
                {
                    tempStr = "Chip Mode " + chipMode + ", not support I2C!";
                }
                ShowLog(tempStr);
                return false;
            }
            if (uint.TryParse(cmbI2CMasterClk.Text, out expectI2cKbps))
            {
                ftStatus = FT4222_SetClock(ftHandle[0], sysclkMap[cmbSysClk.Text]);
                ShowDebug("FT4222_SetClock, Status: " + ftStatus);
                if (ftStatus != FT4222_STATUS.FT4222_OK)
                {
                    ShowLog("Set system clock Fail: " + ftStatus);
                    return false;
                }                
                ftStatus = FT4222_I2CMaster_Init(ftHandle[0], expectI2cKbps);
                ShowDebug("FT4222_I2CMaster_Init, Status: " + ftStatus);
                if (ftStatus != FT4222_STATUS.FT4222_OK)
                {
                    ShowLog("I2C Master Init Fail: " + ftStatus);
                    return false;
                }
                FT4222_ClockRate clk;
                ftStatus = FT4222_GetClock(ftHandle[0], out clk);
                ShowDebug("FT4222_GetClock, Status: " + ftStatus);
                ShowInfo("System Clock: " + clk);
                ShowInfo("Function: I2C Master");
                byte i2cMtp;
                byte sclHp;
                FT4222_I2C_FIND_Mtp(expectI2cKbps, clk, out i2cMtp, out sclHp);
                UInt32 realI2cKbps = FT4222_I2C_GET_REAL_CLOCK(clk, i2cMtp, sclHp);
                if (realI2cKbps != expectI2cKbps)
                {
                    cmbI2CMasterClk.BackColor = Color.LightYellow;
                    ShowLog("Invalid I2C speed. Adjusted to the closest available I2C speed");
                }
                else
                {
                    cmbI2CMasterClk.BackColor = SystemColors.Control;
                }
                ShowInfo("  I2C Master Clock: " + realI2cKbps.ToString() + "Kbit/s");
                groupSpi.Enabled = false;
                groupI2c.Enabled = true;
                txbI2cMasterCmdAddr.Enabled = true;
                btnI2cScanBus.Enabled = true;
                btnI2cMasterGetStatus.Enabled = true;
                btnI2CSlaveGetRxStatus.Enabled = false;
            }
            else
            {
                ShowLog("I2C Clock format invalid");
            }
            if (chipMode == 0)
            {
                panelGpio0.Enabled = false;
                panelGpio1.Enabled = false;
            }
            return true;
        }

        private bool FT4222_Initial_I2C_Slave(byte chipMode)
        {
            FT4222_STATUS ftStatus = 0;
            byte slaveAddr;

            if (FT4222_I2C_IsValid(locidMap[ftHandle[0]], chipMode) == false)
            {
                string tempStr;
                if (chipMode == 0)
                {
                    tempStr = "Chip Mode 0, only interface 0 support I2C!";
                }
                else
                {
                    tempStr = "Chip Mode " + chipMode + ", not support I2C!";
                }
                ShowLog(tempStr);
                return false;
            }
            try
            {
                slaveAddr = Convert.ToByte(txbI2cSlaveAddr.Text, 16);
                if ((slaveAddr == 0) || (slaveAddr > 0x7F))
                {
                    throw new Exception("addr out of range(0x00~0x7F)");
                }
            }
            catch (Exception ex)
            {
                ShowLog("i2c slave addr format error, " + ex.Message);
                throw new Exception("slave addr format error, " + ex.Message);
            }
            ftStatus = FT4222_SetClock(ftHandle[0], sysclkMap[cmbSysClk.Text]);
            ShowDebug("FT4222_SetClock, Status: " + ftStatus);
            if (ftStatus != FT4222_STATUS.FT4222_OK)
            {
                ShowLog("Set system clock Fail: " + ftStatus);
                return false;
            }
            ftStatus = FT4222_I2CSlave_Init(ftHandle[0]);
            ShowDebug("FT4222_I2CSlave_Init, Status: " + ftStatus);
            if (ftStatus != FT4222_STATUS.FT4222_OK)
            {
                ShowLog("I2C Slave Init Fail: " + ftStatus);
                return false;
            }
            ftStatus = FT4222_I2CSlave_SetAddress(ftHandle[0], slaveAddr);
            ShowDebug("FT4222_I2CSlave_SetAddress, Status: " + ftStatus);
            if (ftStatus != FT4222_STATUS.FT4222_OK)
            {
                ShowLog("I2C Slave Set Address Fail: " + ftStatus);
                return false;
            }
            ftStatus = FT4222_I2CSlave_SetClockStretch(ftHandle[0], true);
            ShowDebug("FT4222_I2CSlave_SetClockStretch, Status: " + ftStatus);
            if (ftStatus != FT4222_STATUS.FT4222_OK)
            {
                ShowLog("I2C Slave Set Clock Stretch Fail: " + ftStatus);
                return false;
            }
            ftStatus = FT4222_I2CSlave_SetRespWord(ftHandle[0], 0xFF);
            ShowDebug("FT4222_I2CSlave_SetRespWord, Status: " + ftStatus);
            if (ftStatus != FT4222_STATUS.FT4222_OK)
            {
                ShowLog("I2C Slave Set Response Word Fail: " + ftStatus);
                return false;
            }
            byte Addr;
            ftStatus = FT4222_I2CSlave_GetAddress(ftHandle[0], out Addr);
            ShowDebug("FT4222_I2CSlave_GetAddress, Status: " + ftStatus);
            if (ftStatus != FT4222_STATUS.FT4222_OK)
            {
                ShowLog("I2C Slave Get Address Fail: " + ftStatus);
                return false;
            }
            FT4222_ClockRate clk;
            ftStatus = FT4222_GetClock(ftHandle[0], out clk);
            ShowDebug("FT4222_GetClock, Status: " + ftStatus);
            ShowInfo("System Clock: " + clk);
            ShowInfo("Function: I2C Slave");
            ShowInfo("  I2C Slave Addr: 0x" + txbI2cSlaveAddr.Text);
            txbI2cMasterCmdAddr.Text = txbI2cSlaveAddr.Text;
            groupSpi.Enabled = false;
            groupI2c.Enabled = true;
            txbI2cMasterCmdAddr.Enabled = false;
            btnI2cScanBus.Enabled = false;
            btnI2cMasterGetStatus.Enabled = false;
            btnI2CSlaveGetRxStatus.Enabled = true;
            if (chipMode == 0)
            {
                panelGpio0.Enabled = false;
                panelGpio1.Enabled = false;
            }
            return true;
        }

        private bool FT4222_Initial_Gpio()
        {
            FT4222_STATUS ftStatus = 0;
            if (GpioHandleIndex == 0)
            {
                return false;
            }
            ftStatus = FT4222_SetSuspendOut(ftHandle[GpioHandleIndex], false);
            ShowDebug("FT4222_SetSuspendOut, Status: " + ftStatus);
            if (ftStatus != FT4222_STATUS.FT4222_OK)
            {
                ShowLog("GPIO Set Suspend disable Fail: " + ftStatus);
                return false;
            }
            ftStatus = FT4222_SetWakeUpInterrupt(ftHandle[GpioHandleIndex], false);
            ShowDebug("FT4222_SetWakeUpInterrupt, Status: " + ftStatus);
            if (ftStatus != FT4222_STATUS.FT4222_OK)
            {
                ShowLog("GPIO Set WakeUp disable Fail: " + ftStatus);
                return false;
            }
            GPIO_Dir[] gpioDir = new GPIO_Dir[ft4222_gpio_max];
            for (int portIdx = 0; portIdx < ft4222_gpio_max; portIdx++)
            {
                gpioDir[portIdx] = GPIO_Dir.GPIO_INPUT;
                cmbGpioTrigConditionArray[portIdx].SelectedIndex = 0;
                cmbGpioTrigConditionArray[portIdx].Enabled = false;
            }
            ftStatus = FT4222_GPIO_Init(ftHandle[GpioHandleIndex], gpioDir);
            ShowDebug("FT4222_GPIO_Init, Status: " + ftStatus);
            if (ftStatus != FT4222_STATUS.FT4222_OK)
            {
                ShowLog("GPIO Initial Fail: " + ftStatus);
                return false;
            }
            if (FT4222_VersionMap[ft4222Version.chipVersion] == 'D')
            {
                Thread.Sleep(10);
                ftStatus = FT4222_GPIO_SetWaveFormMode(ftHandle[GpioHandleIndex], false);
                ShowDebug("FT4222_GPIO_SetWaveFormMode, Status: " + ftStatus);
                if (ftStatus != FT4222_STATUS.FT4222_OK)
                {
                    ShowLog(" GPIO Set Wave Form Mode Fail: " + ftStatus);
                    return false;
                }
            }
            for (int portIdx = 0; portIdx < ft4222_gpio_max; portIdx++)
            {
                bool value;
                cmbGpioFuncArray[portIdx].SelectedIndex = 1; //IN
                txbGpioWriteArray[portIdx].Text = "0";
                ftStatus = FT4222_GPIO_Read(ftHandle[GpioHandleIndex], (GPIO_Port)portIdx, out value);
                ShowDebug("FT4222_GPIO_Read, Status: " + ftStatus);
                if (ftStatus != FT4222_STATUS.FT4222_OK)
                {
                    ShowLog("GPIO Read port[" + portIdx + "] Fail: " + ftStatus);
                    return false;
                }
                txbGpioReadArray[portIdx].Text = value ? "1" : "0";
                ShowLog("GPIO Read port[" + portIdx + "]: " + txbGpioReadArray[portIdx].Text);
            }
            return true;
        }

        private async void btnFt4222Connect_Click(object sender, EventArgs e)
        {
            btnFt4222Connect.Enabled = false;
            try
            {
                byte chipMode = 0;
                if (FT4222_OpenDevice(ref chipMode) == false)
                {
                    throw new Exception("Open device fail");
                }
                dataItemNum = 0;
                if (rdbFunSpiMaster.Checked == true)
                {
                    groupSpi.Text = "SPI Master - " + cmbSpiProtocol.Text;
                    if (FT4222_Initial_SPI_Master(chipMode) == false)
                    {
                        throw new Exception("initail SPI master fail");
                    }
                    else
                    {
                        for (int i = 0; i < cmbSpiCsNum.Items.Count; i++)
                        {
                            ShowLog("Initial SPI Master success, interface number: " + i);
                        }
                    }
                    try
                    {
                        await FT4222_Check_SPIMaster_Task(1000);
                    }
                    catch (Exception ex)
                    {
                        ShowErrorBox($"{ex.Message}\nReset power and Set SS pin to high");
                        if (ftHandle[1] != null)
                            FT4222_ChipReset(ftHandle[1]);
                        Thread.Sleep(1000);
                        Environment.Exit(0);
                    }
                }
                if (rdbFunSpiSlave.Checked == true)
                {
                    groupSpi.Text = "SPI Slave - " + cmbSpiProtocol.Text;
                    if (FT4222_Initial_SPI_Slave(chipMode) == false)
                    {
                        throw new Exception("initail SPI slave fail");
                    }
                    else
                    {
                        ShowLog("Initial SPI Slave success, interface number: 0");
                        if (cmbSpiProtocol.Text == "NoProtocol")
                        {
                            string[] lines = {
                                groupSpi.Text + " :",
                                "For Write, Slave send write data first and then Master read.",
                                "For Read, Master send write data first and then Slave read."
                            };
                            string message = string.Join("\n", lines);
                            MessageBox.Show(message, "Note", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            string[] lines = {
                                groupSpi.Text + " :",
                                "For Write and Read, send the Master request with the \"Protocol\" first."                                
                            };
                            string message = string.Join("\n", lines);
                            MessageBox.Show(message, "Note", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
                if (rdbFunI2cMaster.Checked == true)
                {
                    groupI2c.Text = "I2C Master";
                    if (FT4222_Initial_I2C_Master(chipMode) == false)
                    {
                        throw new Exception("initail I2C master fail");
                    }
                    else
                    {
                        ShowLog("Initial I2C Master success, interface number: 0");
                    }
                }
                if (rdbFunI2cSlave.Checked == true)
                {
                    groupI2c.Text = "I2C Slave";
                    if (FT4222_Initial_I2C_Slave(chipMode) == false)
                    {
                        throw new Exception("initail I2C slave fail");
                    }
                    else
                    {
                        ShowLog("Initial I2C Slave success, interface number: 0");
                    }
                }
                if (GpioHandleIndex != 0)
                {
                    ShowLog("Initial GPIO success, interface number: " + GpioHandleIndex);
                }
                groupFunction.Enabled = false;
                cmbUsbDeviceList.Enabled = false;
                btnUsbRefresh.Enabled = false;
                btnFt4222Connect.Enabled = false;
                btnFt4222Disconnect.Enabled = true;
                btnFt4222CmdSend.Enabled = true;
                btnFt4222Reset.Enabled = true;
                cmbSpiLineMode_SelectedIndexChanged(sender, e);
                chbAutoFillCmd_CheckedChanged(sender, e);
                FT4222_DataForm_Create(out ft4222_dt, null);
                timer1.Start();
                if (cmbAutoFillCmd.Items.Count > 0)
                {
                    cmbAutoFillCmd.Focus();
                }
                else
                {
                    btnFt4222Disconnect.Focus();
                }
            }
            catch (Exception ex)
            {
                btnFt4222Disconnect.Enabled = true;
                ShowErrorBox("Device Connect fail, " + ex.Message);
                btnFt4222Disconnect.PerformClick();
            }
        }
        #endregion

        #region Send Command Group
        private bool FT4222_Send_SPI_Master()
        {
            FT4222_STATUS ftStatus = 0;
            byte[] readBuf;
            byte[] writeBuf;
            uint readLen = 0;
            uint writeSingleLen = 0;
            uint writeMultiLen = 0;
            int handleIndex = cmbSpiCsNum.SelectedIndex;
            string[] writeHexStr, writeMultiHexStr;
            if (uint.TryParse(txbSpiRead.Text, out readLen) == false)
            {
                readLen = 0;
            }
            dataItemNum++;
            writeHexStr = txbSpiSingleWrite.Text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (txbSpiSingleWrite.Text == "")
            {
                writeHexStr = new string[0];
            }
            writeSingleLen = (uint)writeHexStr.Length;
            if (cmbSpiLineMode.Text == "SINGLE")
            {
                ushort sizeTransferred = 0;
                writeBuf = new byte[writeSingleLen + readLen];
                readBuf = new byte[writeSingleLen + readLen];
                for (int i = 0; i < writeSingleLen; i++)
                {
                    writeBuf[i] = Convert.ToByte(writeHexStr[i], 16);
                }
                for (int i = 0; i < readLen; i++)
                {
                    writeBuf[i + writeSingleLen] = 0xFF;
                }
                ftStatus = FT4222_SPIMaster_SetLines(ftHandle[handleIndex], FT4222_SPIMode.SPI_IO_SINGLE);
                ShowDebug("FT4222_SPIMaster_SetLines, Status: " + ftStatus);
                ShowLog("Single Write " + writeSingleLen + " bytes, Data: " + txbSpiSingleWrite.Text + ", Read " + readLen + "bytes");
                ftStatus = FT4222_SPIMaster_SingleReadWrite(ftHandle[handleIndex], readBuf, writeBuf, (ushort)writeBuf.Length, out sizeTransferred, true);
                ShowDebug("FT4222_SPIMaster_SingleReadWrite, Status: " + ftStatus);
                if (ftStatus != FT4222_STATUS.FT4222_OK)
                {
                    ShowLog("Single Write NG, status " + ftStatus);
                    return false;
                }
                else
                {
                    Hex_Dump(readBuf, writeSingleLen, 0);
                    Hex_Dump(readBuf, readLen, writeSingleLen);
                    if (ft4222_dt != null)
                    {
                        string hexString = BitConverter.ToString(writeBuf).Replace("-", " ");
                        ft4222_dt.Rows.Add("#" + dataItemNum, "SPIM" + handleIndex, cmbSpiLineMode.Text, "W", writeBuf.Length, hexString);
                        hexString = BitConverter.ToString(readBuf).Replace("-", " ");
                        ft4222_dt.Rows.Add("#" + dataItemNum, "SPIM" + handleIndex, cmbSpiLineMode.Text, "R", readBuf.Length, hexString);
                    }
                }
            }
            else
            {
                UInt32 sizeOfRead = 0;
                if (cmbSpiLineMode.Text == "DUAL")
                {
                    ftStatus = FT4222_SPIMaster_SetLines(ftHandle[handleIndex], FT4222_SPIMode.SPI_IO_DUAL);
                    ShowDebug("FT4222_SPIMaster_SetLines, Status: " + ftStatus);
                }
                if (cmbSpiLineMode.Text == "QUAD")
                {
                    ftStatus = FT4222_SPIMaster_SetLines(ftHandle[handleIndex], FT4222_SPIMode.SPI_IO_QUAD);
                    ShowDebug("FT4222_SPIMaster_SetLines, Status: " + ftStatus);
                }
                if (ftStatus != FT4222_STATUS.FT4222_OK)
                {
                    ShowLog("Spi Master Set Line Fail, status " + ftStatus);
                    return false;
                }
                if (writeSingleLen > 8)
                {
                    ShowLog("Spi Multi Data Format Fail, Single Length must under 8 bytes, Len: " + writeSingleLen);
                    return false;
                }
                writeMultiHexStr = txbSpiMultiWrite.Text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (txbSpiMultiWrite.Text == "")
                {
                    writeMultiHexStr = new string[0];
                }
                writeMultiLen = (uint)writeMultiHexStr.Length;
                writeBuf = new byte[writeSingleLen + writeMultiLen];
                readBuf = new byte[readLen];
                for (int i = 0; i < writeSingleLen; i++)
                {
                    writeBuf[i] = Convert.ToByte(writeHexStr[i], 16);
                }
                for (int i = 0; i < writeMultiLen; i++)
                {
                    writeBuf[i + writeSingleLen] = Convert.ToByte(writeMultiHexStr[i], 16);
                }
                ShowLog("Multi Write Single " + writeSingleLen + " bytes, Data: " + txbSpiSingleWrite.Text +
                            ", Write Multi " + writeMultiLen + " bytes, Data: " + txbSpiMultiWrite.Text + ", Read " + readLen + "bytes");
                ftStatus = FT4222_SPIMaster_MultiReadWrite(ftHandle[handleIndex], readBuf, writeBuf, (byte)writeSingleLen, (ushort)writeMultiLen, (ushort)readLen, out sizeOfRead);
                ShowDebug("FT4222_SPIMaster_MultiReadWrite, Status: " + ftStatus);
                if (ftStatus != FT4222_STATUS.FT4222_OK)
                {
                    ShowLog("Multi Write NG, status " + ftStatus);
                    return false;
                }
                Hex_Dump(readBuf, readLen, 0);
                if (ft4222_dt != null)
                {
                    if (writeSingleLen > 0)
                        ft4222_dt.Rows.Add("#" + dataItemNum, "SPIM" + handleIndex, "SINGLE", "W", writeSingleLen, txbSpiSingleWrite.Text);
                    if (writeMultiLen > 0)
                        ft4222_dt.Rows.Add("#" + dataItemNum, "SPIM" + handleIndex, cmbSpiLineMode.Text, "W", writeMultiLen, txbSpiMultiWrite.Text);
                    if (readLen > 0)
                    {
                        string hexString = BitConverter.ToString(readBuf).Replace("-", " ");
                        ft4222_dt.Rows.Add("#" + dataItemNum, "SPIM" + handleIndex, cmbSpiLineMode.Text, "R", readBuf.Length, hexString);
                    }
                }
            }
            return true;
        }

        private bool FT4222_Send_SPI_Master_Protocol()
        {
            FT4222_STATUS ftStatus = 0;
            byte[] readBuf;
            byte[] writeBuf;
            byte[] writePacket;
            byte serialNum;
            uint readLen = 0;
            uint writeSingleLen = 0;
            int handleIndex = cmbSpiCsNum.SelectedIndex;
            string[] writeHexStr;
            if (uint.TryParse(txbSpiRead.Text, out readLen) == false)
            {
                readLen = 0;
            }
            writeHexStr = txbSpiSingleWrite.Text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (txbSpiSingleWrite.Text == "")
            {
                writeHexStr = new string[0];
            }
            writeSingleLen = (uint)writeHexStr.Length;
            if ( (readLen > 0) && (writeSingleLen > 0) )
            {
                ShowLog("SPI Master Protocol Mode supports either a read or a write in a single command");
                return false;
            }
            dataItemNum++;
            if (cmbSpiLineMode.Text == "SINGLE")
            {
                int userCmdLen = 1;
                ushort sizeTransferred = 0;
                readBuf = new byte[0];
                writeBuf = new byte[writeSingleLen];
                if (ft4222_spi_protocol_user_req)  //define by user
                {
                    if (readLen > 0)
                    {
                        writeBuf = new byte[3];
                        writeBuf[0] = ft4222_spi_protocol_user_read_req;
                        writeBuf[1] = (byte)(readLen << 8);
                        writeBuf[2] = (byte)(readLen);
                    }
                    else
                    {
                        writeBuf = new byte[userCmdLen + writeSingleLen];
                        writeBuf[0] = ft4222_spi_protocol_user_write_req;
                        for (int i = 0; i < writeSingleLen; i++)
                        {
                            writeBuf[i + userCmdLen] = Convert.ToByte(writeHexStr[i], 16);
                        }
                    }
                }
                if ( (writeSingleLen > 0) || (ft4222_spi_protocol_user_req))
                {
                    FT4222_SPIMaster_Protocol_Construct_Packet(out writePacket, writeBuf, out serialNum);
                    string hexString = BitConverter.ToString(writePacket.ToArray()).Replace("-", " ");
                    ShowLog("Write Packet " + writePacket.Length + " bytes, Data: " + hexString);
                    ftStatus = FT4222_SPIMaster_SingleReadWrite(ftHandle[handleIndex], readBuf, writePacket, (ushort)writePacket.Length, out sizeTransferred, true);
                    ShowDebug("FT4222_SPIMaster_SingleReadWrite, Status: " + ftStatus);
                    if (ftStatus != FT4222_STATUS.FT4222_OK)
                    {
                        ShowLog("Single Write NG, status " + ftStatus);
                        return false;
                    }
                    if (ft4222_dt != null)
                    {
                        ft4222_dt.Rows.Add("#" + dataItemNum, "SPIM" + handleIndex, cmbSpiLineMode.Text, "W", writePacket.Length, hexString);
                    }
                    if (cmbSpiProtocol.SelectedIndex == (int)SPI_SlaveProtocol.SPI_SLAVE_WITH_PROTOCOL)
                    {
                        if (FT4222_SPIMaster_Protocol_Get_Write_Ack(ftHandle[handleIndex], serialNum, 5000) == false)
                        {
                            ShowLog("Get Write Ack fail, status " + ftStatus);
                            return false;
                        }
                        else
                        {
                            ShowLog("Get Write Ack");
                        }
                    }
                }
                if (readLen > 0)
                {
                    readBuf = new byte[readLen];
                    ShowLog("Read Response " + readLen + "bytes, waiting...");
                    if (FT4222_SPIMaster_Protocol_Get_Read_Response(ftHandle[handleIndex], readBuf, 5000) == false)
                    {
                        ShowLog("Get Read Response fail, status " + ftStatus);
                        return false;
                    }
                    ShowLog("Receive Protocol Data:");
                    Hex_Dump(readBuf, readLen, 0);
                }
            }   
            return true;
        }

        private bool FT4222_Send_SPI_Slave()
        {
            FT4222_STATUS ftStatus = 0;
            byte[] readBuf;
            byte[] writeBuf;
            ushort readLen = 0;
            uint writeSingleLen = 0;
            int handleIndex = cmbSpiCsNum.SelectedIndex;
            string[] writeHexStr;
            if (ushort.TryParse(txbSpiRead.Text, out readLen) == false)
            {
                readLen = 0;
            }
            dataItemNum++;
            writeHexStr = txbSpiSingleWrite.Text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (txbSpiSingleWrite.Text == "")
            {
                writeHexStr = new string[0];
            }
            writeSingleLen = (uint)writeHexStr.Length;
            if (cmbSpiLineMode.Text == "SINGLE")
            {
                ushort sizeTransferred = 0;
                if (writeSingleLen > 0)
                {
                    writeBuf = new byte[writeSingleLen];
                    for (int i = 0; i < writeSingleLen; i++)
                    {
                        writeBuf[i] = Convert.ToByte(writeHexStr[i], 16);
                    }
                    ShowLog("SPI Slave Write " + writeSingleLen + " bytes, Data: " + txbSpiSingleWrite.Text);
                    ftStatus = FT4222_SPISlave_Write(ftHandle[handleIndex], writeBuf, (ushort)writeBuf.Length, out sizeTransferred);
                    ShowDebug("FT4222_SPISlave_Write, Status: " + ftStatus);
                    if (ftStatus != FT4222_STATUS.FT4222_OK)
                    {
                        ShowLog("Single Write NG, status " + ftStatus);
                        return false;
                    }
                    if (ft4222_dt != null)
                    {
                        ft4222_dt.Rows.Add("#" + dataItemNum, "SPIS" + handleIndex, cmbSpiLineMode.Text, "W", writeSingleLen, txbSpiSingleWrite.Text);                        
                    }
                }
                if(readLen > 0)
                {
                    ushort rxSize = 0;
                    uint recvBytes = 0;
                    int retryMax = 10;
                    sizeTransferred = 0;
                    ShowLog("SPi Slave Read " + readLen + "bytes");
                    readBuf = new byte[readLen + ft4222_usb_buf_size];
                    for (int i = 0; i < retryMax; i++)
                    {
                        ftStatus = FT4222_SPISlave_GetRxStatus(ftHandle[0], out rxSize);
                        ShowDebug("FT4222_SPISlave_GetRxStatus, Status: " + ftStatus);
                        if ( (ftStatus == FT4222_STATUS.FT4222_OK) && (rxSize>0))
                        {
                            int tempRxSize = Math.Min(rxSize, ft4222_usb_buf_size);
                            byte[] tempBuf = new byte[tempRxSize];
                            ftStatus = FT4222_SPISlave_Read(ftHandle[handleIndex], tempBuf, (ushort)tempBuf.Length, out sizeTransferred);
                            ShowDebug("FT4222_SPISlave_Read, Status: " + ftStatus);
                            if (ftStatus != FT4222_STATUS.FT4222_OK)
                            {
                                ShowLog("Single Write NG, status " + ftStatus);
                                return false;
                            }
                            else
                            {
                                Array.Copy(tempBuf, 0, readBuf, recvBytes, sizeTransferred);
                            }
                        }
                        recvBytes += sizeTransferred;
                        if (recvBytes >= readLen)
                            break;
                        Thread.Sleep(10);
                    }
                    if (recvBytes != readLen)
                    {
                        ShowLog("readLedn: " + readLen + ", recvBytes: " + recvBytes);
                    }
                    Hex_Dump(readBuf, recvBytes, 0);
                    if (ft4222_dt != null)
                    {
                        string hexString = BitConverter.ToString(readBuf).Replace("-", " ");
                        hexString = hexString.Substring(0, (int)recvBytes * 3);
                        ft4222_dt.Rows.Add("#" + dataItemNum, "SPIS" + handleIndex, cmbSpiLineMode.Text, "R", recvBytes, hexString);
                    }
                }
            }            
            return true;
        }
       
        private bool FT4222_Send_SPI_Slave_Protocol()
        {
            FT4222_STATUS ftStatus = 0;
            byte[] readBuf;
            byte[] writeBuf;
            ushort readLen = 0;
            uint writeSingleLen = 0;
            int handleIndex = cmbSpiCsNum.SelectedIndex;
            string[] writeHexStr;
            if (ushort.TryParse(txbSpiRead.Text, out readLen) == false)
            {
                readLen = 0;
            }
            writeHexStr = txbSpiSingleWrite.Text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            writeSingleLen = (uint)writeHexStr.Length;
            dataItemNum++;
            if (cmbSpiLineMode.Text == "SINGLE")
            {
                ushort sizeTransferred = 0;
                if (readLen > 0)
                {
                    ushort rxSize = 0;
                    uint recvBytes = 0;
                    int retryMax = 10;
                    sizeTransferred = 0;
                    ShowLog("SPi Slave Read " + readLen + "bytes");
                    readBuf = new byte[readLen + ft4222_usb_buf_size];
                    for (int i = 0; i < retryMax; i++)
                    {
                        ftStatus = FT4222_SPISlave_GetRxStatus(ftHandle[0], out rxSize);
                        ShowDebug("FT4222_SPISlave_GetRxStatus, Status: " + ftStatus);
                        if ((ftStatus == FT4222_STATUS.FT4222_OK) && (rxSize > 0))
                        {
                            int tempRxSize = Math.Min(rxSize, ft4222_usb_buf_size);
                            byte[] tempBuf = new byte[tempRxSize];
                            ftStatus = FT4222_SPISlave_Read(ftHandle[handleIndex], tempBuf, (ushort)tempBuf.Length, out sizeTransferred);
                            ShowDebug("FT4222_SPISlave_Read, Status: " + ftStatus);
                            if (ftStatus != FT4222_STATUS.FT4222_OK)
                            {
                                ShowLog("Single Write NG, status " + ftStatus);
                                return false;
                            }
                            else
                            {
                                Array.Copy(tempBuf, 0, readBuf, recvBytes, sizeTransferred);
                            }
                            recvBytes += sizeTransferred;
                            if (recvBytes >= readLen)
                                break;
                        }
                        Thread.Sleep(10);
                    }
                    if (recvBytes != readLen)
                    {
                        ShowLog("readLedn: " + readLen + ", recvBytes: " + recvBytes);
                        return false;
                    }
                    if (ft4222_dt != null)
                    {
                        string hexString = BitConverter.ToString(readBuf).Replace("-", " ");
                        hexString = hexString.Substring(0, (int)recvBytes * 3);
                        ft4222_dt.Rows.Add("#" + dataItemNum, "SPIS" + handleIndex, cmbSpiLineMode.Text, "R", recvBytes, hexString);
                    }
                    if (ft4222_spi_protocol_user_req)
                    {
                        if (readBuf[0] == ft4222_spi_protocol_user_read_req)
                        {
                            UInt16 respLen = (UInt16)((readBuf[1] << 8) | (readBuf[2]));
                            writeBuf = new byte[respLen];
                            if (respLen > writeSingleLen)
                            {
                                for (uint i = 0; i < writeSingleLen; i++)
                                {
                                    writeBuf[i] = Convert.ToByte(writeHexStr[i], 16);
                                }
                                for (uint i = writeSingleLen; i < respLen; i++)
                                {
                                    writeBuf[i] = (byte)i;
                                }
                            }
                            else
                            {
                                for (int i = 0; i < respLen; i++)
                                {
                                    writeBuf[i] = Convert.ToByte(writeHexStr[i], 16);
                                }
                            }
                            ShowLog("spi user read req, len: " + respLen);
                            ftStatus = FT4222_SPISlave_Write(ftHandle[handleIndex], writeBuf, (ushort)writeBuf.Length, out sizeTransferred);
                            ShowDebug("FT4222_SPISlave_Write, Status: " + ftStatus);
                            if (ftStatus != FT4222_STATUS.FT4222_OK)
                            {
                                ShowLog("Single Write NG, status " + ftStatus);
                                return false;
                            }
                            if (ft4222_dt != null)
                            {
                                string hexString = BitConverter.ToString(writeBuf).Replace("-", " ");
                                ft4222_dt.Rows.Add("#" + dataItemNum, "SPIS" + handleIndex, cmbSpiLineMode.Text, "W", writeBuf.Length, hexString);
                            }
                        }
                        if (readBuf[0] == ft4222_spi_protocol_user_write_req)
                        {
                            ShowLog("spi user write req, len:" + readLen);
                        }
                    }
                    Hex_Dump(readBuf, recvBytes, 0);
                }
            }
            return true;
        }

        private bool FT4222_Send_I2C_Master()
        {
            FT4222_STATUS ftStatus = 0;
            ushort sizeTransferred = 0;
            byte[] readBuf;
            byte[] writeBuf;
            byte cmdAddr = 0;
            uint readLen = 0;
            I2C_MasterFlag flag = I2C_MasterFlag.START | I2C_MasterFlag.STOP;
            byte controllerStatus = 0;

            try
            {
                cmdAddr = Convert.ToByte(txbI2cMasterCmdAddr.Text, 16);
                if ((cmdAddr == 0) || (cmdAddr > 0x7F))
                {
                    throw new Exception("addr out of range(0x00~0x7F)");
                }
            }
            catch (Exception ex)
            {
                ShowLog("I2C Cmd Addr try parse fail!");
                throw new Exception("addr format error, " + ex.Message);
            }
            dataItemNum++;
            if (uint.TryParse(txbI2cRead.Text, out readLen) == false)
            {
                readLen = 0;
            }
            string[] writeHexStr = txbI2cWrite.Text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (txbI2cWrite.Text == "")
            {
                writeHexStr = new string[0];
            }
            if (writeHexStr.Length > 0)
            {
                if (readLen > 0)
                {
                    flag = I2C_MasterFlag.START;
                }
                writeBuf = new byte[writeHexStr.Length];
                try
                {
                    for (int i = 0; i < writeHexStr.Length; i++)
                    {
                        writeBuf[i] = Convert.ToByte(writeHexStr[i], 16);
                    }
                }
                catch (Exception ex)
                {
                    ShowLog("I2C Write command format error");
                    throw new Exception("cmd format error, " + ex.Message);
                }
                ShowLog("I2C @" + txbI2cMasterCmdAddr.Text + " Write " + writeBuf.Length + " bytes, Data: " + txbI2cWrite.Text);
                ftStatus = FT4222_I2CMaster_WriteEx(ftHandle[0], cmdAddr, flag, writeBuf, (ushort)writeBuf.Length, out sizeTransferred);
                ShowDebug("FT4222_I2CMaster_WriteEx, Status: " + ftStatus);
                if (ftStatus != FT4222_STATUS.FT4222_OK)
                {
                    ShowLog("I2C Write NG, status " + ftStatus);
                }
                ftStatus = FT4222_I2CMaster_GetStatus(ftHandle[0], out controllerStatus);
                ShowDebug("FT4222_I2CMaster_GetStatus, Status: " + ftStatus);
                if (ftStatus == FT4222_STATUS.FT4222_OK)
                {
                    if ((FT4222_I2C_IsIdle(controllerStatus) == false) || (FT4222_I2C_IsError(controllerStatus)))
                        ShowLog("I2C Status: 0x" + controllerStatus.ToString("X2"));
                }
                if (ft4222_dt != null)
                {
                    ft4222_dt.Rows.Add("#" + dataItemNum, "I2CM", txbI2cMasterCmdAddr.Text, "W", writeBuf.Length, txbI2cWrite.Text);
                }
                if (FT4222_I2C_IsError(controllerStatus))
                {
                    ShowLog("I2C Write Fail");
                    return false;
                }
            }
            if (readLen > 0)
            {
                if (writeHexStr.Length > 0)
                {
                    flag = I2C_MasterFlag.Repeated_START | I2C_MasterFlag.STOP;
                }
                readBuf = new byte[readLen];
                ShowLog("I2C @" + txbI2cMasterCmdAddr.Text + " Read " + readLen + " bytes");
                ftStatus = FT4222_I2CMaster_ReadEx(ftHandle[0], cmdAddr, flag, readBuf, (ushort)readBuf.Length, out sizeTransferred);
                ShowDebug("FT4222_I2CMaster_ReadEx, Status: " + ftStatus);
                if (ftStatus != FT4222_STATUS.FT4222_OK)
                {
                    ShowLog("I2C Read NG, status " + ftStatus);
                }
                else
                {
                    ftStatus = FT4222_I2CMaster_GetStatus(ftHandle[0], out controllerStatus);
                    ShowDebug("FT4222_I2CMaster_GetStatus, Status: " + ftStatus);
                    if (ftStatus == FT4222_STATUS.FT4222_OK)
                    {
                        if ( (FT4222_I2C_IsIdle(controllerStatus) == false) || (FT4222_I2C_IsError(controllerStatus)) )
                                ShowLog("I2C Status: 0x" + controllerStatus.ToString("X2"));
                    }
                    Hex_Dump(readBuf, (uint)readLen, 0);
                    if (ft4222_dt != null)
                    {
                        string hexString = BitConverter.ToString(readBuf).Replace("-", " ");
                        ft4222_dt.Rows.Add("#" + dataItemNum, "I2CM", txbI2cMasterCmdAddr.Text, "R", readBuf.Length, hexString);
                    }
                }
                if (FT4222_I2C_IsError(controllerStatus))
                {
                    ShowLog("I2C Read Fail");
                    return false;
                }
            }
            return true;
        }
        
        private bool FT4222_Send_I2C_Slave()
        {
            FT4222_STATUS ftStatus = 0;
            ushort sizeTransferred = 0;
            byte[] readBuf;
            byte[] writeBuf;
            uint readLen = 0;

            if (uint.TryParse(txbI2cRead.Text, out readLen) == false)
            {
                readLen = 0;
            }
            dataItemNum++;
            string[] writeHexStr = txbI2cWrite.Text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (txbI2cWrite.Text == "")
            {
                writeHexStr = new string[0];
            }
            if (writeHexStr.Length > 0)
            {
                writeBuf = new byte[writeHexStr.Length];
                for (int i = 0; i < writeHexStr.Length; i++)
                {
                    writeBuf[i] = Convert.ToByte(writeHexStr[i], 16);
                }
                ShowLog("I2C @" + txbI2cSlaveAddr.Text + " Write " + writeBuf.Length + " bytes, Data: " + txbI2cWrite.Text);
                ftStatus = FT4222_I2CSlave_Write(ftHandle[0], writeBuf, (ushort)writeBuf.Length, out sizeTransferred);
                ShowDebug("FT4222_I2CSlave_Write, Status: " + ftStatus);
                if (ftStatus != FT4222_STATUS.FT4222_OK)
                {
                    ShowLog("I2C Write NG, status " + ftStatus);
                }
                if (ft4222_dt != null)
                {
                    ft4222_dt.Rows.Add("#" + dataItemNum, "I2CS", txbI2cSlaveAddr.Text, "W", writeBuf.Length, txbI2cWrite.Text);
                }
            }
            if (readLen > 0)
            {
                ushort rxSize = 0;
                uint recvBytes = 0;
                int retryMax = 10;

                ShowLog("I2C @" + txbI2cSlaveAddr.Text + " Read " + readLen + " bytes");
                readBuf = new byte[readLen + ft4222_usb_buf_size];
                for (int i = 0; i < retryMax; i++)
                {
                    ftStatus = FT4222_I2CSlave_GetRxStatus(ftHandle[0], out rxSize);
                    ShowDebug("FT4222_I2CSlave_GetRxStatus, Status: " + ftStatus);
                    if ((ftStatus == FT4222_STATUS.FT4222_OK) && (rxSize > 0))
                    {
                        int tempRxSize = Math.Min(rxSize, ft4222_usb_buf_size);
                        byte[] tempBuf = new byte[tempRxSize];
                        ftStatus = FT4222_I2CSlave_Read(ftHandle[0], tempBuf, (ushort)tempBuf.Length, out sizeTransferred);
                        ShowDebug("FT4222_I2CSlave_Read, Status: " + ftStatus);
                        if (ftStatus != FT4222_STATUS.FT4222_OK)
                        {
                            ShowLog("I2C Read NG, status " + ftStatus);
                        }
                        else
                        {
                            Array.Copy(tempBuf, 0, readBuf, recvBytes, sizeTransferred);
                        }
                        recvBytes += sizeTransferred;
                        if (recvBytes >= readLen)
                            break;
                    }
                    Thread.Sleep(10);
                }
                if (recvBytes != readLen)
                {
                    ShowLog("readLedn: " + readLen + ", recvBytes: " + recvBytes);
                }
                Hex_Dump(readBuf, recvBytes, 0);
                if (ft4222_dt != null)
                {
                    string hexString = BitConverter.ToString(readBuf).Replace("-", " ");
                    hexString = hexString.Substring(0, (int)recvBytes * 3);
                    ft4222_dt.Rows.Add("#" + dataItemNum, "I2CS", txbI2cSlaveAddr.Text, "R", recvBytes, hexString);
                }
            }
            return true;
        }
        
        private void btnFt4222CmdSend_Click(object sender, EventArgs e)
        {
            btnFt4222CmdSend.Enabled = false;
            try
            {
                if (dataform.Created == false)
                {
                    FT4222_DataForm_Create(out ft4222_dt, ft4222_dt);
                    dataform.WindowState = FormWindowState.Normal;
                    dataform.Show();
                }
                if (rdbFunSpiMaster.Checked == true)
                {
                    if ((cmbSpiProtocol.SelectedIndex == (int)SPI_SlaveProtocol.SPI_SLAVE_WITH_PROTOCOL) ||
                        (cmbSpiProtocol.SelectedIndex == (int)SPI_SlaveProtocol.SPI_SLAVE_NO_ACK))
                    {
                        if ( FT4222_Send_SPI_Master_Protocol() == false)
                        {
                            throw new Exception("send spi master command with protocol fail");
                        }
                    }
                    else
                    {
                        if ( FT4222_Send_SPI_Master() == false)
                        {
                            throw new Exception("send spi master command no protocol fail");
                        }
                    }
                }
                if (rdbFunSpiSlave.Checked == true)
                {
                    if ((cmbSpiProtocol.SelectedIndex == (int)SPI_SlaveProtocol.SPI_SLAVE_WITH_PROTOCOL) ||
                        (cmbSpiProtocol.SelectedIndex == (int)SPI_SlaveProtocol.SPI_SLAVE_NO_ACK))
                    {
                        if (FT4222_Send_SPI_Slave_Protocol() == false)
                        {
                            throw new Exception("send spi slave command with protocol fail");
                        }
                    }
                    else
                    {
                        if (FT4222_Send_SPI_Slave() == false)
                        {
                            throw new Exception("send spi slave command no protocol fail");
                        }
                    }
                }
                if (rdbFunI2cMaster.Checked == true)
                {
                    if ( FT4222_Send_I2C_Master() == false)
                    {
                        throw new Exception("send i2c master command fail");
                    }
                }
                if (rdbFunI2cSlave.Checked == true)
                {
                    if ( FT4222_Send_I2C_Slave() == false)
                    {
                        throw new Exception("send i2c slave command fial");
                    }    
                }
                dataform.SetDataTableFocus();
            }
            catch (Exception ex)
            {
                ShowErrorBox("Command Send fail, " + ex.Message);
            }            
            btnFt4222CmdSend.Enabled = true;
            btnFt4222CmdSend.Focus();
        }
        #endregion

        #region SPI Group
        private bool FT4222_SPIMaster_Protocol_Get_Write_Ack(IntPtr ftHandle, byte serialNum, UInt16 timeoutMs)
        {
            List<byte> readBufList = new List<byte>();
            UInt16 sizeTransferred;
            FT4222_STATUS ft4222Status;
            byte[] tempBuf = new byte[1];
            byte[] writeBuf = new byte[0];
            string outStr = "";

            if (FT4222_SPIMaster_Protocol_Wait_Sync(ftHandle, timeoutMs, out outStr) == false)
            {
                ShowLog(outStr);
                return false;
            }
            readBufList.Add(FT4222_SPI_PROTOCOL_SLAVE_SYNC_WORD);
            tempBuf = new byte[FT4222_SPI_PROTOCOL_SLAVE_HEADER_SIZE - 1];
            ft4222Status = FT4222_SPIMaster_SingleReadWrite(ftHandle, tempBuf, writeBuf, (UInt16)tempBuf.Length, out sizeTransferred, true);
            if (FT4222_STATUS.FT4222_OK != ft4222Status)
            {
                ShowLog("SingleReadWrite Fail, Status: " + ft4222Status);
                return false;
            }
            readBufList.AddRange(tempBuf);
            UInt16 checkSum = FT4222_SPIMaster_Get_CheckSum(readBufList.Take((int)SPI_Protocol_Index.CheckSum).ToArray());
            byte[] cmdAck = new byte[] { 0x5A, 0x84, serialNum, 0x00, 0x00, (byte)(checkSum >> 8), (byte)checkSum };
            string hexString = BitConverter.ToString(readBufList.ToArray()).Replace("-", " ");
            if (readBufList.SequenceEqual(cmdAck) == false)
            {
                ShowLog("not Ack cmd, data: " + hexString);
                return false;
            }
            if (ft4222_dt != null)
            {
                ft4222_dt.Rows.Add("#" + dataItemNum, "SPIM" + cmbSpiCsNum.SelectedIndex, cmbSpiLineMode.Text, "R", readBufList.Count, hexString);
            }
            return true;
        }
        
        private bool FT4222_SPIMaster_Protocol_Get_Read_Response(IntPtr ftHandle, [In, Out] byte[] readBuf, UInt16 timeoutMs)
        {
            List<byte> readBufList = new List<byte>();
            UInt16 sizeTransferred;
            FT4222_STATUS ft4222Status;
            byte[] tempBuf = new byte[1];
            byte[] writeBuf = new byte[0];
            string outStr = "";

            if (FT4222_SPIMaster_Protocol_Wait_Sync(ftHandle, timeoutMs, out outStr) == false)
            {
                ShowLog(outStr);
                return false;
            }
            readBufList.Add(FT4222_SPI_PROTOCOL_SLAVE_SYNC_WORD);
            tempBuf = new byte[FT4222_SPI_PROTOCOL_SLAVE_HEADER_SIZE - (int)SPI_Protocol_Index.DataSize];
            ft4222Status = FT4222_SPIMaster_SingleReadWrite(ftHandle, tempBuf, writeBuf, (UInt16)tempBuf.Length, out sizeTransferred, true);
            if (FT4222_STATUS.FT4222_OK != ft4222Status)
            {
                ShowLog("SingleReadWrite Fail, Status: " + ft4222Status);
                return false;
            }
            if (tempBuf[0] != FT4222_SPI_PROTOCOL_SLAVE_TRANSFER)
            {
                ShowLog("Get Ack Fail");
                return false;
            }
            readBufList.AddRange(tempBuf);
            UInt16 dataSize = (UInt16)((readBufList[(int)SPI_Protocol_Index.DataSize] << 8) | readBufList[(int)SPI_Protocol_Index.DataSize + 1]);
            tempBuf = new byte[2 + dataSize];
            ft4222Status = FT4222_SPIMaster_SingleReadWrite(ftHandle, tempBuf, writeBuf, (UInt16)tempBuf.Length, out sizeTransferred, true);
            if (FT4222_STATUS.FT4222_OK != ft4222Status)
            {
                ShowLog("SingleReadWrite Fail, Status: " + ft4222Status);
                return false;
            }
            readBufList.AddRange(tempBuf);
            string hexString = BitConverter.ToString(readBufList.ToArray()).Replace("-", " ");
            UInt16 checksum1 = (UInt16)((readBufList[dataSize + (int)SPI_Protocol_Index.CheckSum] << 8) | readBufList[dataSize + (int)SPI_Protocol_Index.CheckSum + 1]);
            UInt16 checksum2 = FT4222_SPIMaster_Get_CheckSum(readBufList.Take(dataSize + (int)SPI_Protocol_Index.CheckSum).ToArray());            
            if (checksum1 != checksum2)
            {
                ShowLog("Compare checksum Fail, Data: " + hexString);
                return false;
            }
            if (ft4222_dt != null)
            {
                ft4222_dt.Rows.Add("#" + dataItemNum, "SPIM" + cmbSpiCsNum.SelectedIndex, cmbSpiLineMode.Text, "R", readBuf.Length, hexString);
            }
            if (dataSize > 0)
            {
                for (int i = 0; i < dataSize; i++)
                {
                    readBuf[i] = readBufList[(int)SPI_Protocol_Index.Data + i];
                }
            }
            return true;
        }
        
        private void cmbSpiLineMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbSpiLineMode.Text == "SINGLE")
            {
                txbSpiMultiWrite.Enabled = false;
            }
            else
            {
                txbSpiMultiWrite.Enabled = true;
            }
        }
        #endregion

        #region I2C Group
        private void btnI2cGetStatus_Click(object sender, EventArgs e)
        {
            FT4222_STATUS ftStatus = 0;
            byte controllerStatus;
            ftStatus = FT4222_I2CMaster_GetStatus(ftHandle[0], out controllerStatus);
            ShowDebug("FT4222_I2CMaster_GetStatus, Status: " + ftStatus);
            if (ftStatus == FT4222_STATUS.FT4222_OK)
            {
                ShowLog("I2C Status: 0x" + controllerStatus.ToString("X2"));
                if (FT4222_I2C_IsControllerBusy(controllerStatus))
                {
                    ShowLog("- Controller is busy");
                }
                if (FT4222_I2C_IsError(controllerStatus))
                {
                    ShowLog("- Error condition");
                }
                if (FT4222_I2C_IsAddressNack(controllerStatus))
                {
                    ShowLog("- Address not acknowledged (NACK)");
                }
                if (FT4222_I2C_IsDataNack(controllerStatus))
                {
                    ShowLog("- Data not acknowledged (NACK)");
                }
                if (FT4222_I2C_IsArbLost(controllerStatus))
                {
                    ShowLog("- Arbitration lost");
                }
                if (FT4222_I2C_IsIdle(controllerStatus))
                {
                    ShowLog("- Controller is idle");
                }
                if (FT4222_I2C_IsBusBusy(controllerStatus))
                {
                    ShowLog("- Bus is busy");
                }
            }
        }
        
        private void btnI2CSlaveGetRxStatus_Click(object sender, EventArgs e)
        {
            FT4222_STATUS ftStatus = 0;
            UInt16 RxSize;
            ftStatus = FT4222_I2CSlave_GetRxStatus(ftHandle[0], out RxSize);
            ShowDebug("FT4222_I2CSlave_GetRxStatus, Status: " + ftStatus);
            if (ftStatus == FT4222_STATUS.FT4222_OK)
            {
                ShowLog("RxSize = " + RxSize);
            }
        }

        private void btnI2cScanBus_Click(object sender, EventArgs e)
        {
            FT4222_STATUS ftStatus = 0;
            byte[] readBuf = new byte[1];
            string tempCmdAddr = txbI2cMasterCmdAddr.Text;
            int findCount = 0;
            List<byte> cmdAddrList = new List<byte>();
            btnI2cScanBus.Enabled = false;
            btnI2cMasterGetStatus.Enabled = false;
            btnFt4222CmdSend.Enabled = false;
            try
            {
                txbI2cWrite.Text = "";
                txbI2cRead.Text = "1";
                for (byte cmdAddr = 0x01; cmdAddr < 0x80; cmdAddr++)
                {
                    txbI2cMasterCmdAddr.Text = cmdAddr.ToString("X2");
                    this.Update();
                    ftStatus = FT4222_I2CMaster_Reset(ftHandle[0]);
                    ShowDebug("FT4222_I2CMaster_Reset, Status: " + ftStatus);
                    if (ftStatus != FT4222_STATUS.FT4222_OK)
                    {
                        ShowLog("I2C Reset Fail");
                        break;
                    }
                    Thread.Sleep(1);
                    UInt16 sizeTransferred;
                    ftStatus = FT4222_I2CMaster_ReadEx(ftHandle[0], cmdAddr, I2C_MasterFlag.START_AND_STOP, readBuf, 1, out sizeTransferred);
                    ShowDebug("FT4222_I2CMaster_ReadEx, Status: " + ftStatus);
                    if (ftStatus != FT4222_STATUS.FT4222_OK)
                    {
                        ShowLog("I2C Read Fail, Addr: " + cmdAddr.ToString("X2"));
                        break;
                    }
                    byte controllerStatus;
                    ftStatus = FT4222_I2CMaster_GetStatus(ftHandle[0], out controllerStatus);
                    ShowDebug("FT4222_I2CMaster_GetStatus, Status: " + ftStatus + ", 0x" + controllerStatus.ToString("X2"));
                    if (ftStatus != FT4222_STATUS.FT4222_OK)
                    {
                        ShowLog("I2C Get Status fail");
                        break;
                    }
                    if (FT4222_I2C_IsIdle(controllerStatus) && (FT4222_I2C_IsError(controllerStatus) == false))
                    {
                        findCount++;
                        cmdAddrList.Add(cmdAddr);
                        ShowLog("Find Addr: " + cmdAddr.ToString("X2"));
                    }
                    else
                    {
                        ShowLog("Addr " + cmdAddr.ToString("X2") + ", get status: 0x" + controllerStatus.ToString("X2"));
                        if (FT4222_I2C_IsAddressNack(controllerStatus))
                        {
                            ShowLog("Addr " + cmdAddr.ToString("X2") + " - Address not acknowledged (NACK)");
                        }
                    }
                }
                ShowLog("I2C bus scan find " + findCount + " device");
                Hex_Dump(cmdAddrList.ToArray(), (uint)cmdAddrList.Count, 0);
            }
            catch(Exception ex)
            {
                ShowErrorBox("Scan I2C bus fail, " + ex.Message);
            }
            btnI2cScanBus.Enabled = true;
            btnI2cMasterGetStatus.Enabled = true;
            btnFt4222CmdSend.Enabled = true;
        }
        #endregion

        #region GPIO Group
        private void GPIO_Catch_Wave(out byte[] readBuf, UInt16 timeoutMs, bool isUpload)
        {
            FT4222_STATUS ftStatus;
            List<byte> readBufList = new List<byte>();
            int portIdx = 3;
            ushort queueSize;
            int retryCount = 5;
            int sleepMs = 4;

            System.Diagnostics.Stopwatch stopwatch = new System.Diagnostics.Stopwatch();
            readBuf = new byte[0];
            ftStatus = FT4222_GPIO_SetWaveFormMode(ftHandle[GpioHandleIndex], true);
            ShowDebug("FT4222_GPIO_SetWaveFormMode, Status: " + ftStatus);
            if (ftStatus != FT4222_STATUS.FT4222_OK)
            {
                ShowLog("GPIO set wave form mode Fail: " + ftStatus);
                return;
            }
            stopwatch.Start();
            while (true)
            {
                if (stopwatch.ElapsedMilliseconds >= (timeoutMs + sleepMs*2))
                {
                    ftStatus = FT4222_GPIO_SetWaveFormMode(ftHandle[GpioHandleIndex], false);
                    ShowDebug("FT4222_GPIO_SetWaveFormMode, Status: " + ftStatus);
                    if (ftStatus != FT4222_STATUS.FT4222_OK)
                    {
                        ShowLog("GPIO set wave form mode Fail: " + ftStatus);
                        break;
                    }
                }
                ftStatus = FT4222_GPIO_GetTriggerStatus(ftHandle[GpioHandleIndex], (GPIO_Port)portIdx, out queueSize);
                ShowDebug("FT4222_GPIO_GetTriggerStatus, Status: " + ftStatus);
                if (ftStatus != FT4222_STATUS.FT4222_OK)
                {
                    ShowLog("GPIO Get Trig Status port[" + portIdx + "] Fail: " + ftStatus);
                }
                ShowLog("GPIO Get Trig Status port[" + portIdx + "] size: " + queueSize);
                if (queueSize == 0xFFFF)
                {
                    stopwatch.Stop();
                    ShowErrorBox("GPIO3 get wave fail.");
                    return;
                }
                if (queueSize > 0)
                {
                    ushort sizeofRead;
                    GPIO_Trigger[] tmpTrigEvent = new GPIO_Trigger[queueSize];
                    ftStatus = FT4222_GPIO_ReadTriggerQueue(ftHandle[GpioHandleIndex], (GPIO_Port)portIdx, tmpTrigEvent, queueSize, out sizeofRead);
                    ShowDebug("FT4222_GPIO_ReadTriggerQueue, Status: " + ftStatus);
                    if (ftStatus == FT4222_STATUS.FT4222_OK)
                    {
                        readBufList.AddRange(tmpTrigEvent.Select(t => (byte)t).ToArray());
                    }
                    if (queueSize == 2)
                    {
                        ShowDebug("tempTrigEvent: " + tmpTrigEvent[0] + ", " + tmpTrigEvent[1]);
                        break;
                    }
                }
                else
                {
                    retryCount--;
                    if (retryCount == 0)
                        break;
                }
                Thread.Sleep(sleepMs);
            }
            stopwatch.Stop();
            readBuf = readBufList.ToArray();
            if ( (isUpload) && (readBufList.Count>10))
            {
                double timeInterval = 1;
                if (rdbFunSpiSlave.Checked)
                {
                    ftStatus = FT4222_GPIO_Get_Wave_TimeInterval(ftHandle[0], out timeInterval, "SPIS");
                }
                else if (rdbFunI2cMaster.Checked)
                {
                    ftStatus = FT4222_GPIO_Get_Wave_TimeInterval(ftHandle[0], out timeInterval, "I2CM");
                }
                else if (rdbFunI2cSlave.Checked)
                {
                    ftStatus = FT4222_GPIO_Get_Wave_TimeInterval(ftHandle[0], out timeInterval, "I2CS");
                }
                else
                {
                    ftStatus = FT4222_GPIO_Get_Wave_TimeInterval(ftHandle[0], out timeInterval, "");
                }
                ShowDebug("total time:" + Math.Round(timeInterval * readBuf.Length, 2) + "ms");                
                if (waveform != null)
                    waveform.Dispose();
                waveform = new waveForm(readBuf, timeInterval);
                waveform.Show();
                double freq;
                double duty;
                if ( FT4222_GPIO_WAVE_IS_PWM(readBuf, timeInterval, out freq, out duty) )
                {
                    ShowLog("Wave is PWM, freq:" + freq + "Hz, duty:" + duty + "%");
                }
            }
            return;
        }

        private void btnGpioUpdate_Click(object sender, EventArgs e)
        {
            FT4222_STATUS ftStatus = 0;
            bool value;
            btnGpioUpdate.Enabled = false;
            try
            {
                if (FT4222_GPIO_SetUp() == false)
                {
                    throw new Exception("GPIO set up fail!");
                }
                for (int portIdx = 0; portIdx < 4; portIdx++)
                {
                    if (cmbGpioFuncArray[portIdx].Text == "OUT")
                    {
                        int writeValue = 0;
                        if (int.TryParse(txbGpioWriteArray[portIdx].Text, out writeValue) == true)
                        {
                            if (writeValue == 1)
                            {
                                ftStatus = FT4222_GPIO_Write(ftHandle[GpioHandleIndex], (GPIO_Port)portIdx, true);
                                if (ftStatus != FT4222_STATUS.FT4222_OK)
                                {
                                    throw new Exception("GPIO Write port[" + portIdx + "] Fail: " + ftStatus);
                                }
                                else
                                {
                                    ShowLog("GPIO Write port[" + portIdx + "] High");
                                }
                            }
                            else if (writeValue == 0)
                            {
                                ftStatus = FT4222_GPIO_Write(ftHandle[GpioHandleIndex], (GPIO_Port)portIdx, false);
                                if (ftStatus != FT4222_STATUS.FT4222_OK)
                                {
                                    throw new Exception("GPIO Write port[" + portIdx + "] Fail: " + ftStatus);
                                }
                                else
                                {
                                    ShowLog("GPIO Write port[" + portIdx + "] Low");
                                }
                            }
                            else
                            {
                                throw new Exception("GPIO Write port[" + portIdx + "] invalid value ");
                            }
                        }
                        else
                        {
                            throw new Exception("GPIO Write port[" + portIdx + "] invalid format ");
                        }
                    }
                    if ( (cmbGpioFuncArray[portIdx].Text == "TRIG") || (cmbGpioFuncArray[portIdx].Text == "WAKE_INT"))
                    {
                        ushort queueSize;
                        ftStatus = FT4222_GPIO_GetTriggerStatus(ftHandle[GpioHandleIndex], (GPIO_Port)portIdx, out queueSize);
                        ShowDebug("FT4222_GPIO_GetTriggerStatus, Status: " + ftStatus);
                        if (ftStatus != FT4222_STATUS.FT4222_OK)
                        {
                            throw new Exception("GPIO Get Trig Status port[" + portIdx + "] Fail: " + ftStatus);
                        }
                        ShowLog("GPIO Get Trig Status port[" + portIdx + "] size: " + queueSize);
                        if (queueSize > 0)
                        {
                            ushort sizeofRead;
                            GPIO_Trigger[] tmpTrigEvent = new GPIO_Trigger[queueSize];
                            ftStatus = FT4222_GPIO_ReadTriggerQueue(ftHandle[GpioHandleIndex], (GPIO_Port)portIdx, tmpTrigEvent, queueSize, out sizeofRead);
                            ShowDebug("FT4222_GPIO_ReadTriggerQueue, Status: " + ftStatus);
                            if (ftStatus == FT4222_STATUS.FT4222_OK)
                            {
                                byte[] tempBuf = tmpTrigEvent.Select(t => (byte)t).ToArray();
                                Hex_Dump(tempBuf, sizeofRead, 0);
                            }
                        }
                    }
                    if ((portIdx == 3) && cmbGpio3Func.Text == "WAVE")
                    {
                        byte[] waveBuf;
                        GPIO_Catch_Wave(out waveBuf, 200, true);
                    }
                    // Read All
                    ftStatus = FT4222_GPIO_Read(ftHandle[GpioHandleIndex], (GPIO_Port)portIdx, out value);
                    ShowDebug("FT4222_GPIO_Read, Status: " + ftStatus);
                    if (ftStatus != FT4222_STATUS.FT4222_OK)
                    {
                        throw new Exception("GPIO Read port[" + portIdx + "] Fail: " + ftStatus);
                    }
                    txbGpioReadArray[portIdx].Text = value ? "1" : "0";
                    ShowLog("GPIO Read port[" + portIdx + "]: " + txbGpioReadArray[portIdx].Text);
                }
            }
            catch (Exception ex)
            {
                ShowErrorBox("GPIO Update fail, " + ex.Message);
            }
            btnGpioUpdate.Enabled = true;
            btnGpioUpdate.Focus();
        }

        private bool FT4222_GPIO_SetUp()
        {
            FT4222_STATUS ftStatus = 0;
            //Set GPIO2/SUSPOUT and GPIO3/WAKE_INT
            if (cmbGpio2Func.Text == "SUSPOUT")
            {
                ftStatus = FT4222_SetSuspendOut(ftHandle[GpioHandleIndex], true);
                ShowDebug("FT4222_SetSuspendOut, Status: " + ftStatus);
                if (ftStatus != FT4222_STATUS.FT4222_OK)
                {
                    ShowLog("GPIO Set Suspend enable Fail: " + ftStatus);
                    return false;
                }
            }
            else
            {
                ftStatus = FT4222_SetSuspendOut(ftHandle[GpioHandleIndex], false);
                ShowDebug("FT4222_SetSuspendOut, Status: " + ftStatus);
                if (ftStatus != FT4222_STATUS.FT4222_OK)
                {
                    ShowLog("GPIO Set Suspend disable Fail: " + ftStatus);
                    return false;
                }
            }
            if (cmbGpio3Func.Text == "WAKE_INT")
            {
                ftStatus = FT4222_SetWakeUpInterrupt(ftHandle[GpioHandleIndex], true);
                ShowDebug("FT4222_SetWakeUpInterrupt, Status: " + ftStatus);
                if (ftStatus != FT4222_STATUS.FT4222_OK)
                {
                    ShowLog("GPIO Set WakeUp enable Fail: " + ftStatus);
                    return false;
                }
                GPIO_Trigger trig_flag = 0;
                if (cmbGpio3TrigCondition.Text == "ALL")
                {
                    trig_flag = GPIO_Trigger.GPIO_TRIGGER_RISING | GPIO_Trigger.GPIO_TRIGGER_FALLING | GPIO_Trigger.GPIO_TRIGGER_LEVEL_HIGH | GPIO_Trigger.GPIO_TRIGGER_LEVEL_LOW;
                }
                else
                {
                    trig_flag = (GPIO_Trigger)(1 << cmbGpio3TrigCondition.SelectedIndex);
                }
                ftStatus = FT4222_SetInterruptTrigger(ftHandle[GpioHandleIndex], trig_flag);
                ShowDebug("FT4222_SetInterruptTrigger, Status: " + ftStatus);
                if (ftStatus != FT4222_STATUS.FT4222_OK)
                {
                    ShowLog("GPIO set input trigger Fail: " + ftStatus);
                    return false;
                }
            }
            else
            {
                ftStatus = FT4222_SetWakeUpInterrupt(ftHandle[GpioHandleIndex], false);
                ShowDebug("FT4222_SetWakeUpInterrupt, Status: " + ftStatus);
                if (ftStatus != FT4222_STATUS.FT4222_OK)
                {
                    ShowLog("GPIO Set WakeUp disable Fail: " + ftStatus);
                    return false;
                }
            }
            //Set GPIO Direction
            GPIO_Dir[] gpioDir = new GPIO_Dir[ft4222_gpio_max];
            for (int portIdx = 0; portIdx < ft4222_gpio_max; portIdx++)
            {
                if (cmbGpioFuncArray[portIdx].Text == "OUT")
                {
                    gpioDir[portIdx] = GPIO_Dir.GPIO_OUTPUT;
                }
                else
                {
                    gpioDir[portIdx] = GPIO_Dir.GPIO_INPUT;
                }
                ShowLog("GPIO port[" + portIdx + "] set to " + cmbGpioFuncArray[portIdx].Text);
            }
            ftStatus = FT4222_GPIO_Init(ftHandle[GpioHandleIndex], gpioDir);
            ShowDebug("FT4222_GPIO_Init, Status: " + ftStatus);
            if (ftStatus != FT4222_STATUS.FT4222_OK)
            {
                ShowLog("GPIO Initial Fail: " + ftStatus);
                return false;
            }
            //Set trigger
            for (int portIdx = 0; portIdx < ft4222_gpio_max; portIdx++)
            {
                if (cmbGpioFuncArray[portIdx].Text == "TRIG")
                {
                    GPIO_Trigger trig_flag = 0;
                    if (cmbGpioTrigConditionArray[portIdx].Text == "ALL")
                    {
                        trig_flag = GPIO_Trigger.GPIO_TRIGGER_RISING | GPIO_Trigger.GPIO_TRIGGER_FALLING | GPIO_Trigger.GPIO_TRIGGER_LEVEL_HIGH | GPIO_Trigger.GPIO_TRIGGER_LEVEL_LOW;
                    }
                    else
                    {
                        trig_flag = (GPIO_Trigger)(1 << cmbGpioTrigConditionArray[portIdx].SelectedIndex);
                    }
                    ftStatus = FT4222_GPIO_SetInputTrigger(ftHandle[GpioHandleIndex], (GPIO_Port)portIdx, trig_flag);
                    ShowDebug("FT4222_GPIO_SetInputTrigger, Status: " + ftStatus);
                    if (ftStatus != FT4222_STATUS.FT4222_OK)
                    {
                        ShowLog("GPIO set input trigger Fail: " + ftStatus);
                        return false;
                    }
                }
            }
            ShowLog("GPIO Set Up");
            return true;
        }
        private void cmbGpio0Func_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbGpio0TrigCondition.Enabled = (cmbGpio0Func.Text == "TRIG") ? true : false;
            txbGpio0Write.Enabled = (cmbGpio0Func.Text == "OUT") ? true : false;
        }

        private void cmbGpio1Func_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbGpio1TrigCondition.Enabled = (cmbGpio1Func.Text == "TRIG") ? true : false;
            txbGpio1Write.Enabled = (cmbGpio1Func.Text == "OUT") ? true : false;
        }
        private void cmbGpio2Func_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbGpio2TrigCondition.Enabled = (cmbGpio2Func.Text == "TRIG") ? true : false;
            txbGpio2Write.Enabled = (cmbGpio2Func.Text == "OUT") ? true : false;
        }

        private void cmbGpio3Func_SelectedIndexChanged(object sender, EventArgs e)
        {
            txbGpio3Write.Enabled = (cmbGpio3Func.Text == "OUT") ? true : false;
            if ( (cmbGpio3Func.Text == "TRIG") || (cmbGpio3Func.Text == "WAKE_INT"))
            {
                cmbGpio3TrigCondition.Enabled = true;
            }
            else
            {
                cmbGpio3TrigCondition.Enabled = false;
                if (cmbGpio3Func.Text == "WAVE")
                {
                    if (FT4222_VersionMap[ft4222Version.chipVersion] != 'D')
                    {
                        ShowErrorBox("Only FT4222 verD support WAVEFORM function!");
                        cmbGpio3Func.SelectedIndex = 0;
                        return;
                    }
                }
            }
        }
        #endregion

        #region Data Table
        private void FT4222_DataForm_Create(out DataTable dt, DataTable oldDt)
        {
            if (dataform != null)
            {
                dataform.Dispose();
            }
            dataform = new DataTableForms();
            if (oldDt != null)
            {
                dt = oldDt.Copy();
                dataform.SetTableData(dt, "");
            }
            else
            {
                dt = new DataTable();
                if (groupSpi.Enabled)
                {
                    dataform.SetTableData(dt, "SPI");
                }
                if (groupI2c.Enabled)
                {
                    dataform.SetTableData(dt, "I2C");
                }
            }
            if (groupSpi.Enabled)
            {
                dataform.Text += " SPI";
            }
            if (groupI2c.Enabled)
            {
                dataform.Text += " I2C";
            }
            dataform.Location = new Point(this.Location.X - 100, this.Location.Y + 400);
        }
        #endregion
        
        #region Auto Fill Command
        private enum SPI_Command_Index
        {
            Command_Name = 0,
            Device_Name,
            Line_Mode,
            CS_Number,
            Single_Write,
            Multi_Write,
            Read_Len,
            Max,
        }
        private enum I2C_Command_Index
        {
            Command_Name = 0,
            Device_Name,
            Master_Command_Addr,
            Write,
            Read_Len,
            Max,
        }
        private bool LoadAutoFillCmdFile(string filePath)
        {
            if (!File.Exists(filePath))
            {
                ShowLog($"load file fail, path: {filePath}");
                cmbAutoFillCmd.Enabled = false;
                return false;
            }
            try
            {
                autoFillCmdIndexDic.Clear();
                cmbAutoFillCmd.Items.Clear();
                autoFillCmdLines = File.ReadAllLines(filePath);
                for (int i = 0; i < autoFillCmdLines.Length; i++)
                {
                    string line = autoFillCmdLines[i].Trim();
                    if (string.IsNullOrWhiteSpace(line) || line.StartsWith("//") || line.StartsWith("#"))
                    {
                        continue;
                    }
                    if (line.Contains("//"))
                    {
                        int index = line.IndexOf("//");
                        autoFillCmdLines[i] = line.Substring(0, index);
                    }
                    string[] parts = line.Split(',').Select(s => s.Trim()).ToArray();
                    if (parts.Length > 0)
                    {
                        string commandDev = parts[(int)SPI_Command_Index.Device_Name].ToUpper();
                        if (rdbFunSpiMaster.Checked)
                        {
                            if (commandDev != "SPIM")
                                continue;
                        }
                        if (rdbFunSpiSlave.Checked)
                        {
                            if (commandDev != "SPIS")
                                continue;
                        }
                        if (rdbFunI2cMaster.Checked)
                        {
                            if (commandDev != "I2CM")
                                continue;
                        }
                        if (rdbFunI2cSlave.Checked)
                        {
                            if (commandDev != "I2CS")
                                continue;
                        }
                        if (!autoFillCmdIndexDic.ContainsKey(parts[(int)SPI_Command_Index.Command_Name]))
                        {
                            autoFillCmdIndexDic.Add(parts[(int)SPI_Command_Index.Command_Name], i);
                            cmbAutoFillCmd.Items.Add(parts[(int)SPI_Command_Index.Command_Name]);
                        }
                        else
                        {
                            ShowLog($"Error, find the same command name '{parts[(int)SPI_Command_Index.Command_Name]}'");
                            return false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowLog("Error Load Command fail, " + ex.Message);
                return false;
            }
            if (cmbAutoFillCmd.Items.Count > 0)
            {
                cmbAutoFillCmd.SelectedIndex = 0;
                cmbAutoFillCmd.Enabled = true;
            }
            else
            {
                cmbAutoFillCmd.Enabled = false;
                ShowLog("Can't find match command format");
                return false;
            }
            return true;
        }
        
        private void chbAutoFillCmd_CheckedChanged(object sender, EventArgs e)
        {
            if ((chbAutoFillCmd.Checked) && (btnFt4222CmdSend.Enabled))
            {
                int tempIndex = cmbAutoFillCmd.SelectedIndex;
                if (LoadAutoFillCmdFile(autoFillCmdFilePath))
                {
                    cmbAutoFillCmd.Enabled = true;
                    if (tempIndex > 0)
                    {
                        cmbAutoFillCmd.SelectedIndex = tempIndex;
                    }
                    return;
                }
            }
            cmbAutoFillCmd.Enabled = false;
        }
        
        private void cmbAutoFillCmd_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbAutoFillCmd.SelectedIndex < 0)
            {
                return;
            }
            try
            {
                int cmdLine = autoFillCmdIndexDic[cmbAutoFillCmd.Text];
                string[] parts = autoFillCmdLines[cmdLine].Split(',').Select(s => s.Trim()).ToArray();
                if ( (parts[(int)SPI_Command_Index.Device_Name].ToUpper() == "SPIM") || (parts[(int)SPI_Command_Index.Device_Name].ToUpper() == "SPIS"))
                {
                    if (parts.Length < (int)SPI_Command_Index.Max)
                    {
                        ShowLog("invalid command format, " + cmdLine);
                        return;
                    }
                    if (parts[(int)SPI_Command_Index.Read_Len] == "")
                    {
                        ShowLog("invalid command format, read len must 0~xxxx " + parts[(int)SPI_Command_Index.Read_Len]);
                        return;
                    }
                    cmbSpiLineMode.SelectedIndex = cmbSpiLineMode.FindStringExact(parts[(int)SPI_Command_Index.Line_Mode].ToUpper());
                    if (cmbSpiLineMode.SelectedIndex < 0)
                    {
                        cmbSpiLineMode.SelectedIndex = 0;
                        ShowLog("invalid command format, line mode: " + parts[(int)SPI_Command_Index.Line_Mode].ToUpper());
                        return;
                    }
                    int csNum;
                    if (int.TryParse(parts[3], out csNum) == false)
                    {
                        ShowLog("invalid command format, csNum: " + parts[(int)SPI_Command_Index.CS_Number]);
                        return;
                    }
                    if (csNum >= cmbSpiCsNum.Items.Count)
                    {
                        ShowLog("invalid command format, csNum: " + parts[(int)SPI_Command_Index.CS_Number]);
                        return;
                    }
                    cmbSpiCsNum.SelectedIndex = csNum;
                    txbSpiSingleWrite.Text = parts[(int)SPI_Command_Index.Single_Write];
                    txbSpiMultiWrite.Text = parts[(int)SPI_Command_Index.Multi_Write];
                    txbSpiRead.Text = parts[(int)SPI_Command_Index.Read_Len];
                    cmbSpiLineMode_SelectedIndexChanged(sender, e);
                }
                if ((parts[(int)I2C_Command_Index.Device_Name].ToUpper() == "I2CM") || (parts[(int)I2C_Command_Index.Device_Name].ToUpper() == "I2CS"))
                {
                    if (parts.Length < (int)I2C_Command_Index.Max)
                    {
                        ShowLog("invalid command format, " + cmdLine);
                        return;
                    }
                    if (parts[(int)I2C_Command_Index.Read_Len] == "")
                    {
                        ShowLog("invalid command format, read len must 0~xxxx " + parts[(int)I2C_Command_Index.Read_Len]);
                        return;
                    }
                    if (parts[(int)I2C_Command_Index.Device_Name].ToUpper() == "I2CM")
                    {                        
                        txbI2cMasterCmdAddr.Text = parts[(int)I2C_Command_Index.Master_Command_Addr];
                        try
                        {
                            byte cmdAddr = Convert.ToByte(txbI2cMasterCmdAddr.Text, 16);
                            if ((cmdAddr == 0) || (cmdAddr > 0x7F))
                            {
                                throw new Exception("addr out of range(0x00~0x7F)");
                            }
                        }
                        catch (Exception ex)
                        {
                            ShowLog("I2C master address format error");
                            throw new Exception("addr format error, " + ex.Message);
                        }
                    }
                    txbI2cWrite.Text = parts[(int)I2C_Command_Index.Write];
                    txbI2cRead.Text = parts[(int)I2C_Command_Index.Read_Len];
                }
            }
            catch (Exception ex)
            {
                ShowLog("Error command parser fail, " + ex.Message + ", " + autoFillCmdIndexDic[cmbAutoFillCmd.Text]);
            }
        }
        #endregion
    }
}
