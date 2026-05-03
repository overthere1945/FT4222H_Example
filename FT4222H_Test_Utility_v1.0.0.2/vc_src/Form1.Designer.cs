namespace csharp_ft4222_tool_gui
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.groupFunction = new System.Windows.Forms.GroupBox();
            this.cmbI2CMasterClk = new System.Windows.Forms.ComboBox();
            this.cmbSysClk = new System.Windows.Forms.ComboBox();
            this.cmbSpiClkDiv = new System.Windows.Forms.ComboBox();
            this.label26 = new System.Windows.Forms.Label();
            this.cmbSpiProtocol = new System.Windows.Forms.ComboBox();
            this.label15 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.txbI2cSlaveAddr = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.cmbSpiMode = new System.Windows.Forms.ComboBox();
            this.rdbFunI2cSlave = new System.Windows.Forms.RadioButton();
            this.label12 = new System.Windows.Forms.Label();
            this.rdbFunI2cMaster = new System.Windows.Forms.RadioButton();
            this.rdbFunSpiSlave = new System.Windows.Forms.RadioButton();
            this.txbSpiSpeed = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.rdbFunSpiMaster = new System.Windows.Forms.RadioButton();
            this.groupSpi = new System.Windows.Forms.GroupBox();
            this.cmbSpiCsNum = new System.Windows.Forms.ComboBox();
            this.label21 = new System.Windows.Forms.Label();
            this.txbSpiMultiWrite = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txbSpiSingleWrite = new System.Windows.Forms.TextBox();
            this.txbSpiRead = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.cmbSpiLineMode = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupI2c = new System.Windows.Forms.GroupBox();
            this.btnI2cScanBus = new System.Windows.Forms.Button();
            this.btnI2CSlaveGetRxStatus = new System.Windows.Forms.Button();
            this.label19 = new System.Windows.Forms.Label();
            this.btnI2cMasterGetStatus = new System.Windows.Forms.Button();
            this.txbI2cRead = new System.Windows.Forms.TextBox();
            this.txbI2cWrite = new System.Windows.Forms.TextBox();
            this.txbI2cMasterCmdAddr = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.btnFt4222Reset = new System.Windows.Forms.Button();
            this.cmbUsbDeviceList = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.listBox2 = new System.Windows.Forms.ListBox();
            this.btnUsbRefresh = new System.Windows.Forms.Button();
            this.btnFt4222CmdSend = new System.Windows.Forms.Button();
            this.btnFt4222Connect = new System.Windows.Forms.Button();
            this.btnFt4222Disconnect = new System.Windows.Forms.Button();
            this.groupGpio = new System.Windows.Forms.GroupBox();
            this.panelGpio3 = new System.Windows.Forms.Panel();
            this.txbGpio3Write = new System.Windows.Forms.TextBox();
            this.label24 = new System.Windows.Forms.Label();
            this.cmbGpio3Func = new System.Windows.Forms.ComboBox();
            this.label25 = new System.Windows.Forms.Label();
            this.cmbGpio3TrigCondition = new System.Windows.Forms.ComboBox();
            this.txbGpio3Read = new System.Windows.Forms.TextBox();
            this.labGpio3 = new System.Windows.Forms.Label();
            this.panelGpio2 = new System.Windows.Forms.Panel();
            this.cmbGpio2TrigCondition = new System.Windows.Forms.ComboBox();
            this.txbGpio2Write = new System.Windows.Forms.TextBox();
            this.label22 = new System.Windows.Forms.Label();
            this.cmbGpio2Func = new System.Windows.Forms.ComboBox();
            this.label23 = new System.Windows.Forms.Label();
            this.txbGpio2Read = new System.Windows.Forms.TextBox();
            this.labGpio2 = new System.Windows.Forms.Label();
            this.panelGpio1 = new System.Windows.Forms.Panel();
            this.cmbGpio1TrigCondition = new System.Windows.Forms.ComboBox();
            this.txbGpio1Write = new System.Windows.Forms.TextBox();
            this.label18 = new System.Windows.Forms.Label();
            this.cmbGpio1Func = new System.Windows.Forms.ComboBox();
            this.label20 = new System.Windows.Forms.Label();
            this.txbGpio1Read = new System.Windows.Forms.TextBox();
            this.labGpio1 = new System.Windows.Forms.Label();
            this.panelGpio0 = new System.Windows.Forms.Panel();
            this.cmbGpio0TrigCondition = new System.Windows.Forms.ComboBox();
            this.txbGpio0Write = new System.Windows.Forms.TextBox();
            this.label17 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.cmbGpio0Func = new System.Windows.Forms.ComboBox();
            this.txbGpio0Read = new System.Windows.Forms.TextBox();
            this.labGpio0 = new System.Windows.Forms.Label();
            this.btnGpioUpdate = new System.Windows.Forms.Button();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.chbAutoFillCmd = new System.Windows.Forms.CheckBox();
            this.cmbAutoFillCmd = new System.Windows.Forms.ComboBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label27 = new System.Windows.Forms.Label();
            this.cmbSpiChipSelect = new System.Windows.Forms.ComboBox();
            this.groupFunction.SuspendLayout();
            this.groupSpi.SuspendLayout();
            this.groupI2c.SuspendLayout();
            this.groupGpio.SuspendLayout();
            this.panelGpio3.SuspendLayout();
            this.panelGpio2.SuspendLayout();
            this.panelGpio1.SuspendLayout();
            this.panelGpio0.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // groupFunction
            // 
            this.groupFunction.Controls.Add(this.label27);
            this.groupFunction.Controls.Add(this.cmbSpiChipSelect);
            this.groupFunction.Controls.Add(this.cmbI2CMasterClk);
            this.groupFunction.Controls.Add(this.cmbSysClk);
            this.groupFunction.Controls.Add(this.cmbSpiClkDiv);
            this.groupFunction.Controls.Add(this.label26);
            this.groupFunction.Controls.Add(this.cmbSpiProtocol);
            this.groupFunction.Controls.Add(this.label15);
            this.groupFunction.Controls.Add(this.label3);
            this.groupFunction.Controls.Add(this.label14);
            this.groupFunction.Controls.Add(this.txbI2cSlaveAddr);
            this.groupFunction.Controls.Add(this.label13);
            this.groupFunction.Controls.Add(this.cmbSpiMode);
            this.groupFunction.Controls.Add(this.rdbFunI2cSlave);
            this.groupFunction.Controls.Add(this.label12);
            this.groupFunction.Controls.Add(this.rdbFunI2cMaster);
            this.groupFunction.Controls.Add(this.rdbFunSpiSlave);
            this.groupFunction.Controls.Add(this.txbSpiSpeed);
            this.groupFunction.Controls.Add(this.label2);
            this.groupFunction.Controls.Add(this.rdbFunSpiMaster);
            this.groupFunction.Location = new System.Drawing.Point(24, 46);
            this.groupFunction.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupFunction.Name = "groupFunction";
            this.groupFunction.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupFunction.Size = new System.Drawing.Size(488, 200);
            this.groupFunction.TabIndex = 0;
            this.groupFunction.TabStop = false;
            this.groupFunction.Text = "Function";
            // 
            // cmbI2CMasterClk
            // 
            this.cmbI2CMasterClk.FormattingEnabled = true;
            this.cmbI2CMasterClk.Items.AddRange(new object[] {
            "100",
            "400",
            "1000",
            "3400"});
            this.cmbI2CMasterClk.Location = new System.Drawing.Point(150, 135);
            this.cmbI2CMasterClk.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cmbI2CMasterClk.Name = "cmbI2CMasterClk";
            this.cmbI2CMasterClk.Size = new System.Drawing.Size(76, 28);
            this.cmbI2CMasterClk.TabIndex = 22;
            // 
            // cmbSysClk
            // 
            this.cmbSysClk.FormattingEnabled = true;
            this.cmbSysClk.Items.AddRange(new object[] {
            "24MHz",
            "48MHz",
            "60MHz",
            "80MHz"});
            this.cmbSysClk.Location = new System.Drawing.Point(377, 15);
            this.cmbSysClk.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cmbSysClk.Name = "cmbSysClk";
            this.cmbSysClk.Size = new System.Drawing.Size(88, 28);
            this.cmbSysClk.TabIndex = 21;
            this.cmbSysClk.SelectedIndexChanged += new System.EventHandler(this.cmbSysClk_SelectedIndexChanged);
            // 
            // cmbSpiClkDiv
            // 
            this.cmbSpiClkDiv.FormattingEnabled = true;
            this.cmbSpiClkDiv.Items.AddRange(new object[] {
            "AUTO",
            "DIV_2",
            "DIV_4",
            "DIV_8",
            "DIV_16",
            "DIV_32",
            "DIV_64",
            "DIV_128",
            "DIV_256",
            "DIV_512"});
            this.cmbSpiClkDiv.Location = new System.Drawing.Point(267, 15);
            this.cmbSpiClkDiv.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cmbSpiClkDiv.Name = "cmbSpiClkDiv";
            this.cmbSpiClkDiv.Size = new System.Drawing.Size(100, 28);
            this.cmbSpiClkDiv.TabIndex = 20;
            this.cmbSpiClkDiv.SelectedIndexChanged += new System.EventHandler(this.cmbSpiClkDiv_SelectedIndexChanged);
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.Location = new System.Drawing.Point(8, 109);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(92, 20);
            this.label26.TabIndex = 19;
            this.label26.Text = "SPI Protocol:";
            // 
            // cmbSpiProtocol
            // 
            this.cmbSpiProtocol.FormattingEnabled = true;
            this.cmbSpiProtocol.Items.AddRange(new object[] {
            "Protocol",
            "NoProtocol",
            "NoAck"});
            this.cmbSpiProtocol.Location = new System.Drawing.Point(150, 105);
            this.cmbSpiProtocol.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cmbSpiProtocol.Name = "cmbSpiProtocol";
            this.cmbSpiProtocol.Size = new System.Drawing.Size(117, 28);
            this.cmbSpiProtocol.TabIndex = 18;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(228, 139);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(48, 20);
            this.label15.TabIndex = 16;
            this.label15.Text = "Kbit/s";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(228, 19);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(39, 20);
            this.label3.TabIndex = 15;
            this.label3.Text = "bit/s";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(8, 139);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(122, 20);
            this.label14.TabIndex = 8;
            this.label14.Text = "I2C Master Clock:";
            // 
            // txbI2cSlaveAddr
            // 
            this.txbI2cSlaveAddr.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txbI2cSlaveAddr.Location = new System.Drawing.Point(150, 166);
            this.txbI2cSlaveAddr.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txbI2cSlaveAddr.Name = "txbI2cSlaveAddr";
            this.txbI2cSlaveAddr.Size = new System.Drawing.Size(75, 27);
            this.txbI2cSlaveAddr.TabIndex = 9;
            this.txbI2cSlaveAddr.Text = "5A";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(8, 169);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(145, 20);
            this.label13.TabIndex = 8;
            this.label13.Text = "I2C Slave Addr:(Hex)";
            // 
            // cmbSpiMode
            // 
            this.cmbSpiMode.FormattingEnabled = true;
            this.cmbSpiMode.Items.AddRange(new object[] {
            "Mode0(CPOL:0,CPHA:0)",
            "Mode1(CPOL:0,CPHA:1)",
            "Mode2(CPOL:1,CPHA:0)",
            "Mode3(CPOL:1,CPHA:1)"});
            this.cmbSpiMode.Location = new System.Drawing.Point(150, 45);
            this.cmbSpiMode.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cmbSpiMode.Name = "cmbSpiMode";
            this.cmbSpiMode.Size = new System.Drawing.Size(315, 28);
            this.cmbSpiMode.TabIndex = 14;
            // 
            // rdbFunI2cSlave
            // 
            this.rdbFunI2cSlave.AutoSize = true;
            this.rdbFunI2cSlave.Location = new System.Drawing.Point(376, 168);
            this.rdbFunI2cSlave.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.rdbFunI2cSlave.Name = "rdbFunI2cSlave";
            this.rdbFunI2cSlave.Size = new System.Drawing.Size(90, 24);
            this.rdbFunI2cSlave.TabIndex = 3;
            this.rdbFunI2cSlave.Text = "I2C Slave";
            this.rdbFunI2cSlave.UseVisualStyleBackColor = true;
            this.rdbFunI2cSlave.CheckedChanged += new System.EventHandler(this.rdbFunI2cSlave_CheckedChanged);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(8, 49);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(75, 20);
            this.label12.TabIndex = 13;
            this.label12.Text = "SPI Mode:";
            // 
            // rdbFunI2cMaster
            // 
            this.rdbFunI2cMaster.AutoSize = true;
            this.rdbFunI2cMaster.Location = new System.Drawing.Point(376, 138);
            this.rdbFunI2cMaster.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.rdbFunI2cMaster.Name = "rdbFunI2cMaster";
            this.rdbFunI2cMaster.Size = new System.Drawing.Size(100, 24);
            this.rdbFunI2cMaster.TabIndex = 2;
            this.rdbFunI2cMaster.Text = "I2C Master";
            this.rdbFunI2cMaster.UseVisualStyleBackColor = true;
            this.rdbFunI2cMaster.CheckedChanged += new System.EventHandler(this.rdbFunI2cMaster_CheckedChanged);
            // 
            // rdbFunSpiSlave
            // 
            this.rdbFunSpiSlave.AutoSize = true;
            this.rdbFunSpiSlave.Location = new System.Drawing.Point(376, 108);
            this.rdbFunSpiSlave.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.rdbFunSpiSlave.Name = "rdbFunSpiSlave";
            this.rdbFunSpiSlave.Size = new System.Drawing.Size(89, 24);
            this.rdbFunSpiSlave.TabIndex = 1;
            this.rdbFunSpiSlave.Text = "SPI Slave";
            this.rdbFunSpiSlave.UseVisualStyleBackColor = true;
            this.rdbFunSpiSlave.CheckedChanged += new System.EventHandler(this.rdbFunSpiSlave_CheckedChanged);
            // 
            // txbSpiSpeed
            // 
            this.txbSpiSpeed.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txbSpiSpeed.Location = new System.Drawing.Point(151, 15);
            this.txbSpiSpeed.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txbSpiSpeed.Name = "txbSpiSpeed";
            this.txbSpiSpeed.Size = new System.Drawing.Size(76, 27);
            this.txbSpiSpeed.TabIndex = 3;
            this.txbSpiSpeed.Text = "10000000";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(8, 19);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(127, 20);
            this.label2.TabIndex = 2;
            this.label2.Text = "SPI Master Speed:";
            // 
            // rdbFunSpiMaster
            // 
            this.rdbFunSpiMaster.AutoSize = true;
            this.rdbFunSpiMaster.Location = new System.Drawing.Point(376, 78);
            this.rdbFunSpiMaster.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.rdbFunSpiMaster.Name = "rdbFunSpiMaster";
            this.rdbFunSpiMaster.Size = new System.Drawing.Size(99, 24);
            this.rdbFunSpiMaster.TabIndex = 0;
            this.rdbFunSpiMaster.Text = "SPI Master";
            this.rdbFunSpiMaster.UseVisualStyleBackColor = true;
            this.rdbFunSpiMaster.CheckedChanged += new System.EventHandler(this.rdbFunSpiMaster_CheckedChanged);
            // 
            // groupSpi
            // 
            this.groupSpi.Controls.Add(this.cmbSpiCsNum);
            this.groupSpi.Controls.Add(this.label21);
            this.groupSpi.Controls.Add(this.txbSpiMultiWrite);
            this.groupSpi.Controls.Add(this.label7);
            this.groupSpi.Controls.Add(this.txbSpiSingleWrite);
            this.groupSpi.Controls.Add(this.txbSpiRead);
            this.groupSpi.Controls.Add(this.label6);
            this.groupSpi.Controls.Add(this.label5);
            this.groupSpi.Controls.Add(this.label4);
            this.groupSpi.Controls.Add(this.cmbSpiLineMode);
            this.groupSpi.Controls.Add(this.label1);
            this.groupSpi.Enabled = false;
            this.groupSpi.Location = new System.Drawing.Point(24, 462);
            this.groupSpi.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupSpi.Name = "groupSpi";
            this.groupSpi.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupSpi.Size = new System.Drawing.Size(480, 118);
            this.groupSpi.TabIndex = 2;
            this.groupSpi.TabStop = false;
            this.groupSpi.Text = "SPI";
            // 
            // cmbSpiCsNum
            // 
            this.cmbSpiCsNum.FormattingEnabled = true;
            this.cmbSpiCsNum.Location = new System.Drawing.Point(433, 80);
            this.cmbSpiCsNum.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cmbSpiCsNum.Name = "cmbSpiCsNum";
            this.cmbSpiCsNum.Size = new System.Drawing.Size(39, 28);
            this.cmbSpiCsNum.TabIndex = 13;
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Location = new System.Drawing.Point(405, 84);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(29, 20);
            this.label21.TabIndex = 14;
            this.label21.Text = "CS:";
            // 
            // txbSpiMultiWrite
            // 
            this.txbSpiMultiWrite.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txbSpiMultiWrite.Location = new System.Drawing.Point(129, 49);
            this.txbSpiMultiWrite.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txbSpiMultiWrite.Name = "txbSpiMultiWrite";
            this.txbSpiMultiWrite.Size = new System.Drawing.Size(343, 27);
            this.txbSpiMultiWrite.TabIndex = 12;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(4, 51);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(122, 20);
            this.label7.TabIndex = 11;
            this.label7.Text = "Multi Write:(Hex)";
            // 
            // txbSpiSingleWrite
            // 
            this.txbSpiSingleWrite.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txbSpiSingleWrite.Location = new System.Drawing.Point(129, 18);
            this.txbSpiSingleWrite.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txbSpiSingleWrite.Name = "txbSpiSingleWrite";
            this.txbSpiSingleWrite.Size = new System.Drawing.Size(343, 27);
            this.txbSpiSingleWrite.TabIndex = 10;
            // 
            // txbSpiRead
            // 
            this.txbSpiRead.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txbSpiRead.Location = new System.Drawing.Point(129, 81);
            this.txbSpiRead.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txbSpiRead.Name = "txbSpiRead";
            this.txbSpiRead.Size = new System.Drawing.Size(57, 27);
            this.txbSpiRead.TabIndex = 9;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(189, 84);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(44, 20);
            this.label6.TabIndex = 8;
            this.label6.Text = "bytes";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(4, 84);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(118, 20);
            this.label5.TabIndex = 7;
            this.label5.Text = "Data Read:(Dec)";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(4, 21);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(129, 20);
            this.label4.TabIndex = 6;
            this.label4.Text = "Single Write:(Hex)";
            // 
            // cmbSpiLineMode
            // 
            this.cmbSpiLineMode.FormattingEnabled = true;
            this.cmbSpiLineMode.Items.AddRange(new object[] {
            "SINGLE",
            "DUAL",
            "QUAD"});
            this.cmbSpiLineMode.Location = new System.Drawing.Point(319, 80);
            this.cmbSpiLineMode.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cmbSpiLineMode.Name = "cmbSpiLineMode";
            this.cmbSpiLineMode.Size = new System.Drawing.Size(81, 28);
            this.cmbSpiLineMode.TabIndex = 1;
            this.cmbSpiLineMode.SelectedIndexChanged += new System.EventHandler(this.cmbSpiLineMode_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(235, 84);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(82, 20);
            this.label1.TabIndex = 1;
            this.label1.Text = "Line Mode:";
            // 
            // groupI2c
            // 
            this.groupI2c.Controls.Add(this.btnI2cScanBus);
            this.groupI2c.Controls.Add(this.btnI2CSlaveGetRxStatus);
            this.groupI2c.Controls.Add(this.label19);
            this.groupI2c.Controls.Add(this.btnI2cMasterGetStatus);
            this.groupI2c.Controls.Add(this.txbI2cRead);
            this.groupI2c.Controls.Add(this.txbI2cWrite);
            this.groupI2c.Controls.Add(this.txbI2cMasterCmdAddr);
            this.groupI2c.Controls.Add(this.label11);
            this.groupI2c.Controls.Add(this.label10);
            this.groupI2c.Controls.Add(this.label9);
            this.groupI2c.Enabled = false;
            this.groupI2c.Location = new System.Drawing.Point(518, 462);
            this.groupI2c.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupI2c.Name = "groupI2c";
            this.groupI2c.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupI2c.Size = new System.Drawing.Size(444, 118);
            this.groupI2c.TabIndex = 3;
            this.groupI2c.TabStop = false;
            this.groupI2c.Text = "I2C";
            // 
            // btnI2cScanBus
            // 
            this.btnI2cScanBus.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnI2cScanBus.Location = new System.Drawing.Point(163, 15);
            this.btnI2cScanBus.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnI2cScanBus.Name = "btnI2cScanBus";
            this.btnI2cScanBus.Size = new System.Drawing.Size(136, 30);
            this.btnI2cScanBus.TabIndex = 15;
            this.btnI2cScanBus.Text = "Scan Bus";
            this.btnI2cScanBus.UseVisualStyleBackColor = true;
            this.btnI2cScanBus.Click += new System.EventHandler(this.btnI2cScanBus_Click);
            // 
            // btnI2CSlaveGetRxStatus
            // 
            this.btnI2CSlaveGetRxStatus.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnI2CSlaveGetRxStatus.Location = new System.Drawing.Point(302, 77);
            this.btnI2CSlaveGetRxStatus.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnI2CSlaveGetRxStatus.Name = "btnI2CSlaveGetRxStatus";
            this.btnI2CSlaveGetRxStatus.Size = new System.Drawing.Size(136, 30);
            this.btnI2CSlaveGetRxStatus.TabIndex = 14;
            this.btnI2CSlaveGetRxStatus.Text = "Get RxStatus";
            this.btnI2CSlaveGetRxStatus.UseVisualStyleBackColor = true;
            this.btnI2CSlaveGetRxStatus.Click += new System.EventHandler(this.btnI2CSlaveGetRxStatus_Click);
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(149, 82);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(44, 20);
            this.label19.TabIndex = 13;
            this.label19.Text = "bytes";
            // 
            // btnI2cMasterGetStatus
            // 
            this.btnI2cMasterGetStatus.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnI2cMasterGetStatus.Location = new System.Drawing.Point(302, 15);
            this.btnI2cMasterGetStatus.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnI2cMasterGetStatus.Name = "btnI2cMasterGetStatus";
            this.btnI2cMasterGetStatus.Size = new System.Drawing.Size(136, 30);
            this.btnI2cMasterGetStatus.TabIndex = 7;
            this.btnI2cMasterGetStatus.Text = "Get Status";
            this.btnI2cMasterGetStatus.UseVisualStyleBackColor = true;
            this.btnI2cMasterGetStatus.Click += new System.EventHandler(this.btnI2cGetStatus_Click);
            // 
            // txbI2cRead
            // 
            this.txbI2cRead.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txbI2cRead.Location = new System.Drawing.Point(88, 79);
            this.txbI2cRead.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txbI2cRead.Name = "txbI2cRead";
            this.txbI2cRead.Size = new System.Drawing.Size(57, 27);
            this.txbI2cRead.TabIndex = 6;
            // 
            // txbI2cWrite
            // 
            this.txbI2cWrite.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txbI2cWrite.Location = new System.Drawing.Point(88, 48);
            this.txbI2cWrite.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txbI2cWrite.Name = "txbI2cWrite";
            this.txbI2cWrite.Size = new System.Drawing.Size(350, 27);
            this.txbI2cWrite.TabIndex = 5;
            // 
            // txbI2cMasterCmdAddr
            // 
            this.txbI2cMasterCmdAddr.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txbI2cMasterCmdAddr.Location = new System.Drawing.Point(88, 17);
            this.txbI2cMasterCmdAddr.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txbI2cMasterCmdAddr.Name = "txbI2cMasterCmdAddr";
            this.txbI2cMasterCmdAddr.Size = new System.Drawing.Size(30, 27);
            this.txbI2cMasterCmdAddr.TabIndex = 3;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(6, 82);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(82, 20);
            this.label11.TabIndex = 2;
            this.label11.Text = "Read:(Dec)";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(6, 51);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(84, 20);
            this.label10.TabIndex = 1;
            this.label10.Text = "Write:(Hex)";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(6, 20);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(81, 20);
            this.label9.TabIndex = 0;
            this.label9.Text = "Addr:(Hex)";
            // 
            // listBox1
            // 
            this.listBox1.Font = new System.Drawing.Font("Consolas", 9F);
            this.listBox1.FormattingEnabled = true;
            this.listBox1.HorizontalScrollbar = true;
            this.listBox1.ItemHeight = 18;
            this.listBox1.Location = new System.Drawing.Point(22, 585);
            this.listBox1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(940, 256);
            this.listBox1.TabIndex = 4;
            // 
            // btnFt4222Reset
            // 
            this.btnFt4222Reset.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnFt4222Reset.Location = new System.Drawing.Point(858, 218);
            this.btnFt4222Reset.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnFt4222Reset.Name = "btnFt4222Reset";
            this.btnFt4222Reset.Size = new System.Drawing.Size(104, 35);
            this.btnFt4222Reset.TabIndex = 5;
            this.btnFt4222Reset.Text = "Reset";
            this.btnFt4222Reset.UseVisualStyleBackColor = true;
            this.btnFt4222Reset.Click += new System.EventHandler(this.btnFt4222Reset_Click);
            // 
            // cmbUsbDeviceList
            // 
            this.cmbUsbDeviceList.FormattingEnabled = true;
            this.cmbUsbDeviceList.Location = new System.Drawing.Point(71, 15);
            this.cmbUsbDeviceList.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cmbUsbDeviceList.Name = "cmbUsbDeviceList";
            this.cmbUsbDeviceList.Size = new System.Drawing.Size(441, 28);
            this.cmbUsbDeviceList.TabIndex = 6;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(30, 20);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(39, 20);
            this.label8.TabIndex = 7;
            this.label8.Text = "USB:";
            // 
            // listBox2
            // 
            this.listBox2.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listBox2.FormattingEnabled = true;
            this.listBox2.ItemHeight = 18;
            this.listBox2.Location = new System.Drawing.Point(518, 15);
            this.listBox2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.listBox2.Name = "listBox2";
            this.listBox2.Size = new System.Drawing.Size(327, 256);
            this.listBox2.TabIndex = 8;
            // 
            // btnUsbRefresh
            // 
            this.btnUsbRefresh.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnUsbRefresh.Location = new System.Drawing.Point(858, 74);
            this.btnUsbRefresh.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnUsbRefresh.Name = "btnUsbRefresh";
            this.btnUsbRefresh.Size = new System.Drawing.Size(104, 35);
            this.btnUsbRefresh.TabIndex = 9;
            this.btnUsbRefresh.Text = "Refresh";
            this.btnUsbRefresh.UseVisualStyleBackColor = true;
            this.btnUsbRefresh.Click += new System.EventHandler(this.btnUsbRefresh_Click);
            // 
            // btnFt4222CmdSend
            // 
            this.btnFt4222CmdSend.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.btnFt4222CmdSend.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnFt4222CmdSend.Location = new System.Drawing.Point(850, 296);
            this.btnFt4222CmdSend.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnFt4222CmdSend.Name = "btnFt4222CmdSend";
            this.btnFt4222CmdSend.Size = new System.Drawing.Size(112, 120);
            this.btnFt4222CmdSend.TabIndex = 1;
            this.btnFt4222CmdSend.Text = "SPI/I2C Send Command";
            this.btnFt4222CmdSend.UseVisualStyleBackColor = false;
            this.btnFt4222CmdSend.Click += new System.EventHandler(this.btnFt4222CmdSend_Click);
            // 
            // btnFt4222Connect
            // 
            this.btnFt4222Connect.Enabled = false;
            this.btnFt4222Connect.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnFt4222Connect.Location = new System.Drawing.Point(858, 122);
            this.btnFt4222Connect.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnFt4222Connect.Name = "btnFt4222Connect";
            this.btnFt4222Connect.Size = new System.Drawing.Size(104, 35);
            this.btnFt4222Connect.TabIndex = 14;
            this.btnFt4222Connect.Text = "Connect";
            this.btnFt4222Connect.UseVisualStyleBackColor = true;
            this.btnFt4222Connect.Click += new System.EventHandler(this.btnFt4222Connect_Click);
            // 
            // btnFt4222Disconnect
            // 
            this.btnFt4222Disconnect.Enabled = false;
            this.btnFt4222Disconnect.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnFt4222Disconnect.Location = new System.Drawing.Point(858, 170);
            this.btnFt4222Disconnect.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnFt4222Disconnect.Name = "btnFt4222Disconnect";
            this.btnFt4222Disconnect.Size = new System.Drawing.Size(104, 35);
            this.btnFt4222Disconnect.TabIndex = 15;
            this.btnFt4222Disconnect.Text = "Disonnect";
            this.btnFt4222Disconnect.UseVisualStyleBackColor = true;
            this.btnFt4222Disconnect.Click += new System.EventHandler(this.btnFt4222Disconnect_Click);
            // 
            // groupGpio
            // 
            this.groupGpio.Controls.Add(this.panelGpio3);
            this.groupGpio.Controls.Add(this.panelGpio2);
            this.groupGpio.Controls.Add(this.panelGpio1);
            this.groupGpio.Controls.Add(this.panelGpio0);
            this.groupGpio.Enabled = false;
            this.groupGpio.Location = new System.Drawing.Point(24, 279);
            this.groupGpio.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupGpio.Name = "groupGpio";
            this.groupGpio.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupGpio.Size = new System.Drawing.Size(718, 184);
            this.groupGpio.TabIndex = 16;
            this.groupGpio.TabStop = false;
            this.groupGpio.Text = "GPIO";
            // 
            // panelGpio3
            // 
            this.panelGpio3.Controls.Add(this.txbGpio3Write);
            this.panelGpio3.Controls.Add(this.label24);
            this.panelGpio3.Controls.Add(this.cmbGpio3Func);
            this.panelGpio3.Controls.Add(this.label25);
            this.panelGpio3.Controls.Add(this.cmbGpio3TrigCondition);
            this.panelGpio3.Controls.Add(this.txbGpio3Read);
            this.panelGpio3.Controls.Add(this.labGpio3);
            this.panelGpio3.Location = new System.Drawing.Point(6, 142);
            this.panelGpio3.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelGpio3.Name = "panelGpio3";
            this.panelGpio3.Size = new System.Drawing.Size(701, 38);
            this.panelGpio3.TabIndex = 9;
            // 
            // txbGpio3Write
            // 
            this.txbGpio3Write.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txbGpio3Write.Location = new System.Drawing.Point(461, 4);
            this.txbGpio3Write.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txbGpio3Write.Name = "txbGpio3Write";
            this.txbGpio3Write.Size = new System.Drawing.Size(28, 27);
            this.txbGpio3Write.TabIndex = 13;
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Location = new System.Drawing.Point(435, 10);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(26, 20);
            this.label24.TabIndex = 18;
            this.label24.Text = "W:";
            // 
            // cmbGpio3Func
            // 
            this.cmbGpio3Func.FormattingEnabled = true;
            this.cmbGpio3Func.Items.AddRange(new object[] {
            "OUT",
            "IN",
            "TRIG",
            "WAKE_INT",
            "WAVE"});
            this.cmbGpio3Func.Location = new System.Drawing.Point(234, 5);
            this.cmbGpio3Func.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cmbGpio3Func.Name = "cmbGpio3Func";
            this.cmbGpio3Func.Size = new System.Drawing.Size(120, 28);
            this.cmbGpio3Func.TabIndex = 13;
            this.cmbGpio3Func.SelectedIndexChanged += new System.EventHandler(this.cmbGpio3Func_SelectedIndexChanged);
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Location = new System.Drawing.Point(369, 10);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(21, 20);
            this.label25.TabIndex = 17;
            this.label25.Text = "R:";
            // 
            // cmbGpio3TrigCondition
            // 
            this.cmbGpio3TrigCondition.FormattingEnabled = true;
            this.cmbGpio3TrigCondition.Items.AddRange(new object[] {
            "TRIG_RISING",
            "TRIG_FALLING",
            "TRIG_LEVEL_HIGH",
            "TRIG_LEVEL_LOW",
            "ALL"});
            this.cmbGpio3TrigCondition.Location = new System.Drawing.Point(504, 5);
            this.cmbGpio3TrigCondition.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cmbGpio3TrigCondition.Name = "cmbGpio3TrigCondition";
            this.cmbGpio3TrigCondition.Size = new System.Drawing.Size(190, 28);
            this.cmbGpio3TrigCondition.TabIndex = 8;
            // 
            // txbGpio3Read
            // 
            this.txbGpio3Read.Location = new System.Drawing.Point(392, 4);
            this.txbGpio3Read.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txbGpio3Read.Name = "txbGpio3Read";
            this.txbGpio3Read.ReadOnly = true;
            this.txbGpio3Read.Size = new System.Drawing.Size(28, 27);
            this.txbGpio3Read.TabIndex = 6;
            // 
            // labGpio3
            // 
            this.labGpio3.AutoSize = true;
            this.labGpio3.Location = new System.Drawing.Point(9, 10);
            this.labGpio3.Name = "labGpio3";
            this.labGpio3.Size = new System.Drawing.Size(213, 20);
            this.labGpio3.TabIndex = 0;
            this.labGpio3.Text = "Pin16: GPIO3/WAKE_INT/WAVE";
            // 
            // panelGpio2
            // 
            this.panelGpio2.Controls.Add(this.cmbGpio2TrigCondition);
            this.panelGpio2.Controls.Add(this.txbGpio2Write);
            this.panelGpio2.Controls.Add(this.label22);
            this.panelGpio2.Controls.Add(this.cmbGpio2Func);
            this.panelGpio2.Controls.Add(this.label23);
            this.panelGpio2.Controls.Add(this.txbGpio2Read);
            this.panelGpio2.Controls.Add(this.labGpio2);
            this.panelGpio2.Location = new System.Drawing.Point(6, 100);
            this.panelGpio2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelGpio2.Name = "panelGpio2";
            this.panelGpio2.Size = new System.Drawing.Size(701, 38);
            this.panelGpio2.TabIndex = 9;
            // 
            // cmbGpio2TrigCondition
            // 
            this.cmbGpio2TrigCondition.FormattingEnabled = true;
            this.cmbGpio2TrigCondition.Items.AddRange(new object[] {
            "TRIG_RISING",
            "TRIG_FALLING",
            "TRIG_LEVEL_HIGH",
            "TRIG_LEVEL_LOW",
            "ALL"});
            this.cmbGpio2TrigCondition.Location = new System.Drawing.Point(504, 5);
            this.cmbGpio2TrigCondition.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cmbGpio2TrigCondition.Name = "cmbGpio2TrigCondition";
            this.cmbGpio2TrigCondition.Size = new System.Drawing.Size(190, 28);
            this.cmbGpio2TrigCondition.TabIndex = 19;
            // 
            // txbGpio2Write
            // 
            this.txbGpio2Write.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txbGpio2Write.Location = new System.Drawing.Point(461, 4);
            this.txbGpio2Write.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txbGpio2Write.Name = "txbGpio2Write";
            this.txbGpio2Write.Size = new System.Drawing.Size(28, 27);
            this.txbGpio2Write.TabIndex = 15;
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Location = new System.Drawing.Point(435, 10);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(26, 20);
            this.label22.TabIndex = 16;
            this.label22.Text = "W:";
            // 
            // cmbGpio2Func
            // 
            this.cmbGpio2Func.FormattingEnabled = true;
            this.cmbGpio2Func.Items.AddRange(new object[] {
            "OUT",
            "IN",
            "TRIG",
            "SUSPOUT"});
            this.cmbGpio2Func.Location = new System.Drawing.Point(234, 5);
            this.cmbGpio2Func.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cmbGpio2Func.Name = "cmbGpio2Func";
            this.cmbGpio2Func.Size = new System.Drawing.Size(120, 28);
            this.cmbGpio2Func.TabIndex = 14;
            this.cmbGpio2Func.SelectedIndexChanged += new System.EventHandler(this.cmbGpio2Func_SelectedIndexChanged);
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Location = new System.Drawing.Point(369, 10);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(21, 20);
            this.label23.TabIndex = 15;
            this.label23.Text = "R:";
            // 
            // txbGpio2Read
            // 
            this.txbGpio2Read.Location = new System.Drawing.Point(392, 4);
            this.txbGpio2Read.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txbGpio2Read.Name = "txbGpio2Read";
            this.txbGpio2Read.ReadOnly = true;
            this.txbGpio2Read.Size = new System.Drawing.Size(28, 27);
            this.txbGpio2Read.TabIndex = 6;
            // 
            // labGpio2
            // 
            this.labGpio2.AutoSize = true;
            this.labGpio2.Location = new System.Drawing.Point(9, 10);
            this.labGpio2.Name = "labGpio2";
            this.labGpio2.Size = new System.Drawing.Size(203, 20);
            this.labGpio2.TabIndex = 0;
            this.labGpio2.Text = "Pin15: GPIO2/SS3O/SUSPOUT";
            // 
            // panelGpio1
            // 
            this.panelGpio1.Controls.Add(this.cmbGpio1TrigCondition);
            this.panelGpio1.Controls.Add(this.txbGpio1Write);
            this.panelGpio1.Controls.Add(this.label18);
            this.panelGpio1.Controls.Add(this.cmbGpio1Func);
            this.panelGpio1.Controls.Add(this.label20);
            this.panelGpio1.Controls.Add(this.txbGpio1Read);
            this.panelGpio1.Controls.Add(this.labGpio1);
            this.panelGpio1.Location = new System.Drawing.Point(6, 59);
            this.panelGpio1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelGpio1.Name = "panelGpio1";
            this.panelGpio1.Size = new System.Drawing.Size(701, 38);
            this.panelGpio1.TabIndex = 9;
            // 
            // cmbGpio1TrigCondition
            // 
            this.cmbGpio1TrigCondition.FormattingEnabled = true;
            this.cmbGpio1TrigCondition.Items.AddRange(new object[] {
            "TRIG_RISING",
            "TRIG_FALLING",
            "TRIG_LEVEL_HIGH",
            "TRIG_LEVEL_LOW",
            "ALL"});
            this.cmbGpio1TrigCondition.Location = new System.Drawing.Point(504, 5);
            this.cmbGpio1TrigCondition.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cmbGpio1TrigCondition.Name = "cmbGpio1TrigCondition";
            this.cmbGpio1TrigCondition.Size = new System.Drawing.Size(190, 28);
            this.cmbGpio1TrigCondition.TabIndex = 20;
            // 
            // txbGpio1Write
            // 
            this.txbGpio1Write.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txbGpio1Write.Location = new System.Drawing.Point(461, 4);
            this.txbGpio1Write.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txbGpio1Write.Name = "txbGpio1Write";
            this.txbGpio1Write.Size = new System.Drawing.Size(28, 27);
            this.txbGpio1Write.TabIndex = 13;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(435, 10);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(26, 20);
            this.label18.TabIndex = 14;
            this.label18.Text = "W:";
            // 
            // cmbGpio1Func
            // 
            this.cmbGpio1Func.FormattingEnabled = true;
            this.cmbGpio1Func.Items.AddRange(new object[] {
            "OUT",
            "IN",
            "TRIG"});
            this.cmbGpio1Func.Location = new System.Drawing.Point(234, 5);
            this.cmbGpio1Func.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cmbGpio1Func.Name = "cmbGpio1Func";
            this.cmbGpio1Func.Size = new System.Drawing.Size(120, 28);
            this.cmbGpio1Func.TabIndex = 13;
            this.cmbGpio1Func.SelectedIndexChanged += new System.EventHandler(this.cmbGpio1Func_SelectedIndexChanged);
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(369, 10);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(21, 20);
            this.label20.TabIndex = 13;
            this.label20.Text = "R:";
            // 
            // txbGpio1Read
            // 
            this.txbGpio1Read.Location = new System.Drawing.Point(392, 4);
            this.txbGpio1Read.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txbGpio1Read.Name = "txbGpio1Read";
            this.txbGpio1Read.ReadOnly = true;
            this.txbGpio1Read.Size = new System.Drawing.Size(28, 27);
            this.txbGpio1Read.TabIndex = 6;
            // 
            // labGpio1
            // 
            this.labGpio1.AutoSize = true;
            this.labGpio1.Location = new System.Drawing.Point(9, 10);
            this.labGpio1.Name = "labGpio1";
            this.labGpio1.Size = new System.Drawing.Size(169, 20);
            this.labGpio1.TabIndex = 0;
            this.labGpio1.Text = "Pin14: GPIO1/SS2O/SDA";
            // 
            // panelGpio0
            // 
            this.panelGpio0.Controls.Add(this.cmbGpio0TrigCondition);
            this.panelGpio0.Controls.Add(this.txbGpio0Write);
            this.panelGpio0.Controls.Add(this.label17);
            this.panelGpio0.Controls.Add(this.label16);
            this.panelGpio0.Controls.Add(this.cmbGpio0Func);
            this.panelGpio0.Controls.Add(this.txbGpio0Read);
            this.panelGpio0.Controls.Add(this.labGpio0);
            this.panelGpio0.Location = new System.Drawing.Point(6, 19);
            this.panelGpio0.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelGpio0.Name = "panelGpio0";
            this.panelGpio0.Size = new System.Drawing.Size(701, 38);
            this.panelGpio0.TabIndex = 8;
            // 
            // cmbGpio0TrigCondition
            // 
            this.cmbGpio0TrigCondition.FormattingEnabled = true;
            this.cmbGpio0TrigCondition.Items.AddRange(new object[] {
            "TRIG_RISING",
            "TRIG_FALLING",
            "TRIG_LEVEL_HIGH",
            "TRIG_LEVEL_LOW",
            "ALL"});
            this.cmbGpio0TrigCondition.Location = new System.Drawing.Point(504, 5);
            this.cmbGpio0TrigCondition.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cmbGpio0TrigCondition.Name = "cmbGpio0TrigCondition";
            this.cmbGpio0TrigCondition.Size = new System.Drawing.Size(190, 28);
            this.cmbGpio0TrigCondition.TabIndex = 21;
            // 
            // txbGpio0Write
            // 
            this.txbGpio0Write.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txbGpio0Write.Location = new System.Drawing.Point(461, 4);
            this.txbGpio0Write.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txbGpio0Write.Name = "txbGpio0Write";
            this.txbGpio0Write.Size = new System.Drawing.Size(28, 27);
            this.txbGpio0Write.TabIndex = 12;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(435, 10);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(26, 20);
            this.label17.TabIndex = 11;
            this.label17.Text = "W:";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(369, 10);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(21, 20);
            this.label16.TabIndex = 10;
            this.label16.Text = "R:";
            // 
            // cmbGpio0Func
            // 
            this.cmbGpio0Func.FormattingEnabled = true;
            this.cmbGpio0Func.Items.AddRange(new object[] {
            "OUT",
            "IN",
            "TRIG"});
            this.cmbGpio0Func.Location = new System.Drawing.Point(233, 5);
            this.cmbGpio0Func.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cmbGpio0Func.Name = "cmbGpio0Func";
            this.cmbGpio0Func.Size = new System.Drawing.Size(120, 28);
            this.cmbGpio0Func.TabIndex = 9;
            this.cmbGpio0Func.SelectedIndexChanged += new System.EventHandler(this.cmbGpio0Func_SelectedIndexChanged);
            // 
            // txbGpio0Read
            // 
            this.txbGpio0Read.Location = new System.Drawing.Point(392, 4);
            this.txbGpio0Read.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txbGpio0Read.Name = "txbGpio0Read";
            this.txbGpio0Read.ReadOnly = true;
            this.txbGpio0Read.Size = new System.Drawing.Size(28, 27);
            this.txbGpio0Read.TabIndex = 6;
            // 
            // labGpio0
            // 
            this.labGpio0.AutoSize = true;
            this.labGpio0.Location = new System.Drawing.Point(9, 10);
            this.labGpio0.Name = "labGpio0";
            this.labGpio0.Size = new System.Drawing.Size(164, 20);
            this.labGpio0.TabIndex = 0;
            this.labGpio0.Text = "Pin13: GPIO0/SS1O/SCL";
            // 
            // btnGpioUpdate
            // 
            this.btnGpioUpdate.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.btnGpioUpdate.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnGpioUpdate.Location = new System.Drawing.Point(751, 296);
            this.btnGpioUpdate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnGpioUpdate.Name = "btnGpioUpdate";
            this.btnGpioUpdate.Size = new System.Drawing.Size(90, 120);
            this.btnGpioUpdate.TabIndex = 10;
            this.btnGpioUpdate.Text = "GPIO Update";
            this.btnGpioUpdate.UseVisualStyleBackColor = false;
            this.btnGpioUpdate.Click += new System.EventHandler(this.btnGpioUpdate_Click);
            // 
            // timer1
            // 
            this.timer1.Interval = 500;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // chbAutoFillCmd
            // 
            this.chbAutoFillCmd.AutoSize = true;
            this.chbAutoFillCmd.Checked = true;
            this.chbAutoFillCmd.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chbAutoFillCmd.Location = new System.Drawing.Point(35, 255);
            this.chbAutoFillCmd.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.chbAutoFillCmd.Name = "chbAutoFillCmd";
            this.chbAutoFillCmd.Size = new System.Drawing.Size(121, 24);
            this.chbAutoFillCmd.TabIndex = 18;
            this.chbAutoFillCmd.Text = "Auto Fill Cmd";
            this.chbAutoFillCmd.UseVisualStyleBackColor = true;
            this.chbAutoFillCmd.CheckedChanged += new System.EventHandler(this.chbAutoFillCmd_CheckedChanged);
            // 
            // cmbAutoFillCmd
            // 
            this.cmbAutoFillCmd.Enabled = false;
            this.cmbAutoFillCmd.FormattingEnabled = true;
            this.cmbAutoFillCmd.Location = new System.Drawing.Point(164, 253);
            this.cmbAutoFillCmd.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cmbAutoFillCmd.Name = "cmbAutoFillCmd";
            this.cmbAutoFillCmd.Size = new System.Drawing.Size(348, 28);
            this.cmbAutoFillCmd.TabIndex = 19;
            this.cmbAutoFillCmd.SelectedIndexChanged += new System.EventHandler(this.cmbAutoFillCmd_SelectedIndexChanged);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::csharp_ft4222_tool_gui.Properties.Resources.FTDILogo;
            this.pictureBox1.Location = new System.Drawing.Point(850, 12);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(121, 57);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 20;
            this.pictureBox1.TabStop = false;
            // 
            // label27
            // 
            this.label27.AutoSize = true;
            this.label27.Location = new System.Drawing.Point(8, 79);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(98, 20);
            this.label27.TabIndex = 25;
            this.label27.Text = "SPI CS Active:";
            // 
            // cmbSpiChipSelect
            // 
            this.cmbSpiChipSelect.FormattingEnabled = true;
            this.cmbSpiChipSelect.Items.AddRange(new object[] {
            "Low",
            "High"});
            this.cmbSpiChipSelect.Location = new System.Drawing.Point(150, 75);
            this.cmbSpiChipSelect.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cmbSpiChipSelect.Name = "cmbSpiChipSelect";
            this.cmbSpiChipSelect.Size = new System.Drawing.Size(117, 28);
            this.cmbSpiChipSelect.TabIndex = 24;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(982, 853);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btnGpioUpdate);
            this.Controls.Add(this.cmbAutoFillCmd);
            this.Controls.Add(this.chbAutoFillCmd);
            this.Controls.Add(this.groupGpio);
            this.Controls.Add(this.btnFt4222Disconnect);
            this.Controls.Add(this.btnFt4222Connect);
            this.Controls.Add(this.btnFt4222CmdSend);
            this.Controls.Add(this.btnUsbRefresh);
            this.Controls.Add(this.listBox2);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.cmbUsbDeviceList);
            this.Controls.Add(this.btnFt4222Reset);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.groupI2c);
            this.Controls.Add(this.groupSpi);
            this.Controls.Add(this.groupFunction);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.Text = "FTDI FT4222H Test Utility";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupFunction.ResumeLayout(false);
            this.groupFunction.PerformLayout();
            this.groupSpi.ResumeLayout(false);
            this.groupSpi.PerformLayout();
            this.groupI2c.ResumeLayout(false);
            this.groupI2c.PerformLayout();
            this.groupGpio.ResumeLayout(false);
            this.panelGpio3.ResumeLayout(false);
            this.panelGpio3.PerformLayout();
            this.panelGpio2.ResumeLayout(false);
            this.panelGpio2.PerformLayout();
            this.panelGpio1.ResumeLayout(false);
            this.panelGpio1.PerformLayout();
            this.panelGpio0.ResumeLayout(false);
            this.panelGpio0.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupFunction;
        private System.Windows.Forms.RadioButton rdbFunI2cSlave;
        private System.Windows.Forms.RadioButton rdbFunI2cMaster;
        private System.Windows.Forms.RadioButton rdbFunSpiSlave;
        private System.Windows.Forms.RadioButton rdbFunSpiMaster;
        private System.Windows.Forms.GroupBox groupSpi;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupI2c;
        private System.Windows.Forms.ComboBox cmbSpiLineMode;
        private System.Windows.Forms.TextBox txbSpiSpeed;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.Button btnFt4222Reset;
        private System.Windows.Forms.TextBox txbSpiMultiWrite;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txbSpiSingleWrite;
        private System.Windows.Forms.TextBox txbSpiRead;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cmbUsbDeviceList;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ListBox listBox2;
        private System.Windows.Forms.Button btnUsbRefresh;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button btnFt4222CmdSend;
        private System.Windows.Forms.TextBox txbI2cMasterCmdAddr;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button btnI2cMasterGetStatus;
        private System.Windows.Forms.TextBox txbI2cRead;
        private System.Windows.Forms.TextBox txbI2cWrite;
        private System.Windows.Forms.Button btnFt4222Connect;
        private System.Windows.Forms.Button btnFt4222Disconnect;
        private System.Windows.Forms.ComboBox cmbSpiMode;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txbI2cSlaveAddr;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.GroupBox groupGpio;
        private System.Windows.Forms.Label labGpio0;
        private System.Windows.Forms.TextBox txbGpio0Read;
        private System.Windows.Forms.Panel panelGpio0;
        private System.Windows.Forms.Panel panelGpio3;
        private System.Windows.Forms.ComboBox cmbGpio3TrigCondition;
        private System.Windows.Forms.TextBox txbGpio3Read;
        private System.Windows.Forms.Label labGpio3;
        private System.Windows.Forms.Panel panelGpio2;
        private System.Windows.Forms.TextBox txbGpio2Read;
        private System.Windows.Forms.Label labGpio2;
        private System.Windows.Forms.Panel panelGpio1;
        private System.Windows.Forms.TextBox txbGpio1Read;
        private System.Windows.Forms.Label labGpio1;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.ComboBox cmbSpiCsNum;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Button btnGpioUpdate;
        private System.Windows.Forms.Button btnI2CSlaveGetRxStatus;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.CheckBox chbAutoFillCmd;
        private System.Windows.Forms.ComboBox cmbAutoFillCmd;
        private System.Windows.Forms.ComboBox cmbSpiProtocol;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnI2cScanBus;
        private System.Windows.Forms.ComboBox cmbGpio3Func;
        private System.Windows.Forms.TextBox txbGpio0Write;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.ComboBox cmbGpio0Func;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.ComboBox cmbGpio2Func;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.ComboBox cmbGpio1Func;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.TextBox txbGpio3Write;
        private System.Windows.Forms.TextBox txbGpio2Write;
        private System.Windows.Forms.TextBox txbGpio1Write;
        private System.Windows.Forms.ComboBox cmbGpio2TrigCondition;
        private System.Windows.Forms.ComboBox cmbGpio1TrigCondition;
        private System.Windows.Forms.ComboBox cmbGpio0TrigCondition;
        private System.Windows.Forms.ComboBox cmbSysClk;
        private System.Windows.Forms.ComboBox cmbSpiClkDiv;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.ComboBox cmbI2CMasterClk;
        private System.Windows.Forms.Label label27;
        private System.Windows.Forms.ComboBox cmbSpiChipSelect;
    }
}

