// 파일명: MainForm.cs
// 목적: Himax DSP FT4222 SPI 이미지 Viewer의 Windows Forms UI를 구성한다.
// 기능: USB 장치 선택, LocID 0x1232 연결, GPIO Pin 선택, Header 표시, JPEG/YUV420P Viewer 표시, 자동 저장, Event Notification 옵션, SPI Mode 선택 옵션을 제공한다.
// change(add)-hyungchul-20260503-2335

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace HimaxDspFt4222Viewer
{
    internal sealed class MainForm : Form
    {
        private const int MaxLogTextLength = 200000;                  // 로그 TextBox가 과도하게 커지지 않도록 제한하는 문자 수다.

        private readonly Ft4222Controller _controller;                // FT4222 제어 객체다.
        private readonly AsyncImageSaver _imageSaver;                 // Background 이미지 저장 객체다.

        private ComboBox _cmbDevices;                                 // USB 장치 ComboBox다.
        private Button _btnRefresh;                                   // USB Refresh 버튼이다.
        private Button _btnConnect;                                   // Connect 버튼이다.
        private Button _btnDisconnect;                                // Disconnect 버튼이다.
        private Button _btnStart;                                     // Capture Start 버튼이다.
        private Button _btnStop;                                      // Capture Stop 버튼이다.

        private TextBox _txtTargetLocId;                              // Target LocID TextBox다.
        private TextBox _txtWidth;                                    // YUV Width TextBox다.
        private TextBox _txtHeight;                                   // YUV Height TextBox다.
        private ComboBox _cmbSpiMode;                                 // change(add)-hyungchul-20260504-1425: SPI Mode 선택 ComboBox다.
        private TextBox _txtSpiReadDelayMs;                           // change(add)-hyungchul-20260504-1425: Rising Edge 후 SPI Read 지연 시간 TextBox다.
        private TextBox _txtSaveFolder;                               // 저장 Folder TextBox다.
        private Button _btnBrowseFolder;                              // 저장 Folder Browse 버튼이다.

        private CheckBox _chkSaveImage;                               // 이미지 자동 저장 CheckBox다.
        private CheckBox _chkUseEventNotification;                    // FT Event Notification 사용 CheckBox다.
        private CheckBox _chkPin13;                                   // Pin13 GPIO0 선택 CheckBox다.
        private CheckBox _chkPin14;                                   // Pin14 GPIO1 선택 CheckBox다.
        private CheckBox _chkPin15;                                   // Pin15 GPIO2 선택 CheckBox다.
        private CheckBox _chkPin16;                                   // Pin16 GPIO3 선택 CheckBox다.

        private PictureBox _pictureViewer;                            // 이미지 Viewer PictureBox다.
        private TextBox _txtHeaderDebug;                              // Header Debug TextBox다.
        private TextBox _txtLog;                                      // Log TextBox다.

        private TextBox _infoType;                                    // Header Type 표시 TextBox다.
        private TextBox _infoSize;                                    // Header Data Size 표시 TextBox다.
        private TextBox _infoIllumi;                                  // Illumination 표시 TextBox다.
        private TextBox _infoSimi;                                    // Similarity 표시 TextBox다.
        private TextBox _infoScene;                                   // Scene 표시 TextBox다.
        private TextBox _infoOccl;                                    // Occlusion 표시 TextBox다.
        private TextBox _infoBlur;                                    // Blur 표시 TextBox다.
        private TextBox _infoExposure;                                // Exposure 표시 TextBox다.
        private TextBox _infoAnalogGain;                              // Analog Gain 표시 TextBox다.
        private TextBox _infoDigitalGain;                             // Digital Gain 표시 TextBox다.

        private volatile int _frameWidth = 640;                       // YUV420P 변환용 Width 기본값이다.
        private volatile int _frameHeight = 480;                      // YUV420P 변환용 Height 기본값이다.
        private bool _uiReady;                                        // 초기 UI 설정 중 Checkbox 메시지 팝업을 막는 Flag다.
        private bool _captureRunning;                                 // Capture 실행 상태 Flag다.

        // 함수명: MainForm
        // 목적 및 기능: UI와 FT4222 Controller, Image Saver를 초기화한다.
        // 입력 변수: 없음
        // 출력 변수: 없음
        // 리턴 값: 생성자이므로 없음
        // change(add)-hyungchul-20260503-2335
        public MainForm()
        {
            _controller = new Ft4222Controller();                      // FT4222 Controller를 생성한다.
            _imageSaver = new AsyncImageSaver(8);                      // 저장 Queue 최대 8개로 Background Saver를 생성한다.
            _controller.LogGenerated += Controller_LogGenerated;       // Controller 로그 Event를 연결한다.
            _controller.FrameReceived += Controller_FrameReceived;     // Frame 수신 Event를 연결한다.
            _imageSaver.LogGenerated += Controller_LogGenerated;       // Image Saver 로그 Event를 연결한다.

            BuildUserInterface();                                      // 모든 UI Control을 생성한다.
            SetConnectedUiState(false);                                // 초기 상태를 미연결 UI로 설정한다.
            _uiReady = true;                                           // Checkbox 변경 메시지를 허용한다.
            RefreshDeviceList();                                       // 시작 시 USB 장치 목록을 읽는다.
        }

        // 함수명: BuildUserInterface
        // 목적 및 기능: WinForms Control을 코드로 생성하고 배치한다.
        // 입력 변수: 없음
        // 출력 변수: 없음
        // 리턴 값: 없음
        // change(add)-hyungchul-20260503-2335
        private void BuildUserInterface()
        {
            Text = "Himax DSP FT4222 SPI Image Viewer v1.0.0";         // Form 제목을 설정한다.
            StartPosition = FormStartPosition.CenterScreen;            // 화면 중앙에서 시작하도록 설정한다.
            MinimumSize = new Size(1320, 760);                         // change(add)-hyungchul-20260504-1425: SPI Mode/Delay UI가 보이도록 최소 폭을 넓힌다.                         // 최소 창 크기를 설정한다.
            Size = new Size(1380, 850);                                // change(add)-hyungchul-20260504-1425: SPI Mode/Delay UI가 보이도록 기본 폭을 넓힌다.                                // 기본 창 크기를 설정한다.
            AutoScaleMode = AutoScaleMode.Font;                        // Font 기반 AutoScale을 사용한다.

            TableLayoutPanel root = new TableLayoutPanel();            // 전체 화면 Layout Panel을 생성한다.
            root.Dock = DockStyle.Fill;                                // Form 전체를 채우도록 설정한다.
            root.ColumnCount = 1;                                      // Column 하나만 사용한다.
            root.RowCount = 3;                                         // 설정/Viewer/Log 3개 Row를 사용한다.
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 185));  // 상단 설정 영역 높이를 고정한다.
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));   // 중앙 Viewer 영역은 남은 공간을 사용한다.
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 190));  // 하단 Log 영역 높이를 고정한다.
            Controls.Add(root);                                        // Root Panel을 Form에 추가한다.

            Panel topPanel = new Panel();                              // 상단 설정 Panel을 생성한다.
            topPanel.Dock = DockStyle.Fill;                            // 상단 Row를 채우도록 설정한다.
            root.Controls.Add(topPanel, 0, 0);                          // Root 첫 Row에 추가한다.

            BuildTopPanel(topPanel);                                   // 상단 설정 Control을 생성한다.
            BuildViewerPanel(root);                                    // 중앙 Viewer와 Header Control을 생성한다.
            BuildLogPanel(root);                                       // 하단 Log Control을 생성한다.
        }

        // 함수명: BuildTopPanel
        // 목적 및 기능: USB, LocID, 해상도, 저장, GPIO 선택 UI를 생성한다.
        // 입력 변수: panel - Control을 추가할 상단 Panel
        // 출력 변수: 없음
        // 리턴 값: 없음
        // change(add)-hyungchul-20260503-2335
        private void BuildTopPanel(Panel panel)
        {
            GroupBox group = new GroupBox();                           // 설정 GroupBox를 생성한다.
            group.Text = "FT4222 / SPI / GPIO 설정";                  // GroupBox 제목을 설정한다.
            group.Dock = DockStyle.Fill;                               // 상단 Panel 전체를 채우도록 설정한다.
            panel.Controls.Add(group);                                 // 상단 Panel에 GroupBox를 추가한다.

            Label usbLabel = CreateLabel("USB:", 15, 28, 55);         // USB Label을 생성한다.
            group.Controls.Add(usbLabel);                              // GroupBox에 USB Label을 추가한다.

            _cmbDevices = new ComboBox();                              // USB 장치 ComboBox를 생성한다.
            _cmbDevices.DropDownStyle = ComboBoxStyle.DropDownList;    // 목록에서만 선택하도록 설정한다.
            _cmbDevices.SetBounds(70, 24, 560, 25);                    // 위치와 크기를 설정한다.
            group.Controls.Add(_cmbDevices);                           // GroupBox에 ComboBox를 추가한다.

            _btnRefresh = CreateButton("Refresh", 645, 23, 90, 28, BtnRefresh_Click); // Refresh 버튼을 생성한다.
            group.Controls.Add(_btnRefresh);                           // GroupBox에 Refresh 버튼을 추가한다.
            _btnConnect = CreateButton("Connect", 745, 23, 90, 28, BtnConnect_Click); // Connect 버튼을 생성한다.
            group.Controls.Add(_btnConnect);                           // GroupBox에 Connect 버튼을 추가한다.
            _btnDisconnect = CreateButton("Disconnect", 845, 23, 95, 28, BtnDisconnect_Click); // Disconnect 버튼을 생성한다.
            group.Controls.Add(_btnDisconnect);                        // GroupBox에 Disconnect 버튼을 추가한다.
            _btnStart = CreateButton("Capture Start", 955, 23, 110, 28, BtnStart_Click); // Capture Start 버튼을 생성한다.
            group.Controls.Add(_btnStart);                             // GroupBox에 Start 버튼을 추가한다.
            _btnStop = CreateButton("Capture Stop", 1075, 23, 110, 28, BtnStop_Click); // Capture Stop 버튼을 생성한다.
            group.Controls.Add(_btnStop);                              // GroupBox에 Stop 버튼을 추가한다.

            group.Controls.Add(CreateLabel("Target LocID(Hex):", 15, 63, 125)); // Target LocID Label을 추가한다.
            _txtTargetLocId = CreateTextBox("1232", 145, 59, 80, false); // Target LocID 기본값 1232를 설정한다.
            group.Controls.Add(_txtTargetLocId);                       // GroupBox에 Target LocID TextBox를 추가한다.

            group.Controls.Add(CreateLabel("Width:", 245, 63, 55));    // Width Label을 추가한다.
            _txtWidth = CreateTextBox("640", 300, 59, 70, false);      // Width 기본값 640을 설정한다.
            _txtWidth.TextChanged += TxtWidthHeight_TextChanged;       // Width 변경 Event를 연결한다.
            group.Controls.Add(_txtWidth);                             // GroupBox에 Width TextBox를 추가한다.

            group.Controls.Add(CreateLabel("Height:", 390, 63, 60));   // Height Label을 추가한다.
            _txtHeight = CreateTextBox("480", 450, 59, 70, false);     // Height 기본값 480을 설정한다.
            _txtHeight.TextChanged += TxtWidthHeight_TextChanged;      // Height 변경 Event를 연결한다.
            group.Controls.Add(_txtHeight);                            // GroupBox에 Height TextBox를 추가한다.

            _chkSaveImage = CreateCheckBox("이미지 자동 저장", 545, 60, 140, false); // 자동 저장 CheckBox를 생성한다.
            _chkSaveImage.CheckedChanged += CommonCheckBox_CheckedChanged; // CheckBox 변경 Event를 연결한다.
            group.Controls.Add(_chkSaveImage);                         // GroupBox에 저장 CheckBox를 추가한다.

            _chkUseEventNotification = CreateCheckBox("FT Event Notification 사용", 700, 60, 200, true); // Event Notification CheckBox를 생성한다.
            _chkUseEventNotification.CheckedChanged += CommonCheckBox_CheckedChanged; // CheckBox 변경 Event를 연결한다.
            group.Controls.Add(_chkUseEventNotification);              // GroupBox에 Event CheckBox를 추가한다.

            // change(add)-hyungchul-20260504-1425 시작: SPI Mode와 Rising Edge 후 SPI Read 지연 시간을 UI에서 선택할 수 있도록 한다.
            group.Controls.Add(CreateLabel("SPI Mode:", 915, 63, 75)); // SPI Mode Label을 추가한다.
            _cmbSpiMode = new ComboBox();                              // SPI Mode ComboBox를 생성한다.
            _cmbSpiMode.DropDownStyle = ComboBoxStyle.DropDownList;    // 목록에서만 선택하도록 설정한다.
            _cmbSpiMode.Items.Add("Mode0(CPOL0/CPHA0)");              // SPI Mode0 항목을 추가한다.
            _cmbSpiMode.Items.Add("Mode1(CPOL0/CPHA1)");              // SPI Mode1 항목을 추가한다.
            _cmbSpiMode.Items.Add("Mode2(CPOL1/CPHA0)");              // SPI Mode2 항목을 추가한다.
            _cmbSpiMode.Items.Add("Mode3(CPOL1/CPHA1)");              // SPI Mode3 항목을 추가한다.
            _cmbSpiMode.SelectedIndex = 1;                             // 현재 HimaxDSP 테스트에서 Header가 정상 수신된 Mode1을 기본값으로 설정한다.
            _cmbSpiMode.SetBounds(990, 59, 150, 25);                   // 위치와 크기를 설정한다.
            group.Controls.Add(_cmbSpiMode);                           // GroupBox에 SPI Mode ComboBox를 추가한다.

            group.Controls.Add(CreateLabel("Read Delay(ms):", 1150, 63, 105)); // SPI Read 지연 Label을 추가한다.
            _txtSpiReadDelayMs = CreateTextBox("50", 1260, 59, 55, false); // Rising Edge 후 SPI Read 지연 기본값을 50ms로 설정한다.
            group.Controls.Add(_txtSpiReadDelayMs);                    // GroupBox에 SPI Read 지연 TextBox를 추가한다.
            // change(add)-hyungchul-20260504-1425 끝

            group.Controls.Add(CreateLabel("Save Folder:", 15, 100, 90)); // 저장 Folder Label을 추가한다.
            _txtSaveFolder = CreateTextBox(Path.Combine(Application.StartupPath, "Images"), 105, 96, 740, false); // 저장 Folder 기본 경로를 설정한다.
            group.Controls.Add(_txtSaveFolder);                        // GroupBox에 저장 Folder TextBox를 추가한다.
            _btnBrowseFolder = CreateButton("Browse", 855, 95, 85, 28, BtnBrowseFolder_Click); // Browse 버튼을 생성한다.
            group.Controls.Add(_btnBrowseFolder);                      // GroupBox에 Browse 버튼을 추가한다.

            Label gpioLabel = CreateLabel("Interrupt GPIO:", 15, 137, 110); // GPIO 선택 Label을 생성한다.
            group.Controls.Add(gpioLabel);                             // GroupBox에 GPIO 선택 Label을 추가한다.
            _chkPin13 = CreateCheckBox("Pin13 GPIO0", 125, 136, 120, false); // Pin13 CheckBox를 생성한다.
            _chkPin14 = CreateCheckBox("Pin14 GPIO1", 255, 136, 120, false); // Pin14 CheckBox를 생성한다.
            _chkPin15 = CreateCheckBox("Pin15 GPIO2", 385, 136, 120, false); // Pin15 CheckBox를 생성한다.
            _chkPin16 = CreateCheckBox("Pin16 GPIO3/WAKE_INT", 515, 136, 180, true); // Pin16 CheckBox를 기본 선택으로 생성한다.
            _chkPin13.CheckedChanged += CommonCheckBox_CheckedChanged; // Pin13 Event를 연결한다.
            _chkPin14.CheckedChanged += CommonCheckBox_CheckedChanged; // Pin14 Event를 연결한다.
            _chkPin15.CheckedChanged += CommonCheckBox_CheckedChanged; // Pin15 Event를 연결한다.
            _chkPin16.CheckedChanged += CommonCheckBox_CheckedChanged; // Pin16 Event를 연결한다.
            group.Controls.Add(_chkPin13);                             // GroupBox에 Pin13 CheckBox를 추가한다.
            group.Controls.Add(_chkPin14);                             // GroupBox에 Pin14 CheckBox를 추가한다.
            group.Controls.Add(_chkPin15);                             // GroupBox에 Pin15 CheckBox를 추가한다.
            group.Controls.Add(_chkPin16);                             // GroupBox에 Pin16 CheckBox를 추가한다.

            Label fixedLabel = CreateLabel("SPI: Master / 15MHz / CS Active Low / Mode는 위 옵션에서 선택", 715, 137, 430); // change(add)-hyungchul-20260504-1425: SPI Mode 선택 안내 Label을 생성한다.
            group.Controls.Add(fixedLabel);                            // GroupBox에 SPI 설정 안내를 추가한다.
        }

        // 함수명: BuildViewerPanel
        // 목적 및 기능: 이미지 Viewer와 Header 정보 표시 UI를 생성한다.
        // 입력 변수: root - 전체 Root Layout
        // 출력 변수: 없음
        // 리턴 값: 없음
        // change(add)-hyungchul-20260503-2335
        private void BuildViewerPanel(TableLayoutPanel root)
        {
            SplitContainer split = new SplitContainer();               // Viewer와 Header를 나누는 SplitContainer를 생성한다.
            split.Dock = DockStyle.Fill;                               // 중앙 Row 전체를 채우도록 설정한다.
            split.Orientation = Orientation.Vertical;                  // 좌우 분할로 설정한다.
            split.SplitterDistance = 760;                              // 좌측 Viewer 기본 폭을 설정한다.
            root.Controls.Add(split, 0, 1);                             // Root 중앙 Row에 추가한다.

            GroupBox viewerGroup = new GroupBox();                     // Viewer GroupBox를 생성한다.
            viewerGroup.Text = "Viewer";                              // Viewer 제목을 설정한다.
            viewerGroup.Dock = DockStyle.Fill;                         // 좌측 Panel을 채우도록 설정한다.
            split.Panel1.Controls.Add(viewerGroup);                    // Split 좌측에 추가한다.

            _pictureViewer = new PictureBox();                         // PictureBox를 생성한다.
            _pictureViewer.Dock = DockStyle.Fill;                      // Viewer 영역 전체를 채우도록 설정한다.
            _pictureViewer.BorderStyle = BorderStyle.FixedSingle;      // 테두리를 설정한다.
            _pictureViewer.BackColor = Color.Black;                    // 배경을 검정으로 설정한다.
            _pictureViewer.SizeMode = PictureBoxSizeMode.Zoom;         // 비율 유지 Zoom 표시를 사용한다.
            viewerGroup.Controls.Add(_pictureViewer);                  // Viewer GroupBox에 PictureBox를 추가한다.

            GroupBox infoGroup = new GroupBox();                       // Header 정보 GroupBox를 생성한다.
            infoGroup.Text = "Header 정보 / Debug";                   // GroupBox 제목을 설정한다.
            infoGroup.Dock = DockStyle.Fill;                           // 우측 Panel을 채우도록 설정한다.
            split.Panel2.Controls.Add(infoGroup);                      // Split 우측에 추가한다.

            _infoType = AddInfoRow(infoGroup, "Type", 15, 28);        // Type 표시 Row를 추가한다.
            _infoSize = AddInfoRow(infoGroup, "Data Size", 15, 58);   // Data Size 표시 Row를 추가한다.
            _infoIllumi = AddInfoRow(infoGroup, "Illumi", 15, 88);    // Illumi 표시 Row를 추가한다.
            _infoSimi = AddInfoRow(infoGroup, "Similarity", 15, 118); // Similarity 표시 Row를 추가한다.
            _infoScene = AddInfoRow(infoGroup, "Scene", 15, 148);     // Scene 표시 Row를 추가한다.
            _infoOccl = AddInfoRow(infoGroup, "Occlusion", 15, 178);  // Occlusion 표시 Row를 추가한다.
            _infoBlur = AddInfoRow(infoGroup, "Blur", 15, 208);       // Blur 표시 Row를 추가한다.
            _infoExposure = AddInfoRow(infoGroup, "Exposure(ms)", 15, 238); // Exposure 표시 Row를 추가한다.
            _infoAnalogGain = AddInfoRow(infoGroup, "Analog Gain", 15, 268); // Analog Gain 표시 Row를 추가한다.
            _infoDigitalGain = AddInfoRow(infoGroup, "Digital Gain", 15, 298); // Digital Gain 표시 Row를 추가한다.

            Label debugLabel = CreateLabel("Header Debug Text", 15, 332, 200); // Header Debug Label을 생성한다.
            infoGroup.Controls.Add(debugLabel);                         // GroupBox에 Debug Label을 추가한다.
            _txtHeaderDebug = new TextBox();                            // Header Debug TextBox를 생성한다.
            _txtHeaderDebug.Multiline = true;                           // 여러 줄 표시를 활성화한다.
            _txtHeaderDebug.ScrollBars = ScrollBars.Both;               // 가로/세로 ScrollBar를 활성화한다.
            _txtHeaderDebug.ReadOnly = true;                            // 사용자가 편집하지 못하도록 설정한다.
            _txtHeaderDebug.WordWrap = false;                           // Hex Debug 가독성을 위해 줄바꿈을 끈다.
            _txtHeaderDebug.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right; // 크기 변경에 반응하도록 설정한다.
            _txtHeaderDebug.SetBounds(15, 355, 400, 180);               // 위치와 크기를 설정한다.
            infoGroup.Controls.Add(_txtHeaderDebug);                    // GroupBox에 Debug TextBox를 추가한다.
        }

        // 함수명: BuildLogPanel
        // 목적 및 기능: 하단 로그 TextBox를 생성한다.
        // 입력 변수: root - 전체 Root Layout
        // 출력 변수: 없음
        // 리턴 값: 없음
        // change(add)-hyungchul-20260503-2335
        private void BuildLogPanel(TableLayoutPanel root)
        {
            GroupBox logGroup = new GroupBox();                         // Log GroupBox를 생성한다.
            logGroup.Text = "Log";                                      // Log 제목을 설정한다.
            logGroup.Dock = DockStyle.Fill;                             // 하단 Row 전체를 채우도록 설정한다.
            root.Controls.Add(logGroup, 0, 2);                           // Root 하단 Row에 추가한다.

            _txtLog = new TextBox();                                    // Log TextBox를 생성한다.
            _txtLog.Dock = DockStyle.Fill;                              // Log GroupBox 전체를 채우도록 설정한다.
            _txtLog.Multiline = true;                                   // 여러 줄 로그를 활성화한다.
            _txtLog.ScrollBars = ScrollBars.Both;                       // 가로/세로 ScrollBar를 활성화한다.
            _txtLog.ReadOnly = true;                                    // 편집을 방지한다.
            _txtLog.WordWrap = false;                                   // 로그 가독성을 위해 자동 줄바꿈을 끈다.
            logGroup.Controls.Add(_txtLog);                             // Log GroupBox에 TextBox를 추가한다.
        }

        // 함수명: AddInfoRow
        // 목적 및 기능: Header 정보용 Label과 ReadOnly TextBox 한 줄을 추가한다.
        // 입력 변수: parent - 부모 Control, labelText - Label 문자열, x - X 좌표, y - Y 좌표
        // 출력 변수: 없음
        // 리턴 값: 생성된 TextBox
        // change(add)-hyungchul-20260503-2335
        private TextBox AddInfoRow(Control parent, string labelText, int x, int y)
        {
            Label label = CreateLabel(labelText + ":", x, y + 4, 110); // 항목 Label을 생성한다.
            parent.Controls.Add(label);                                 // 부모 Control에 Label을 추가한다.
            TextBox textBox = CreateTextBox(string.Empty, x + 115, y, 190, true); // ReadOnly TextBox를 생성한다.
            parent.Controls.Add(textBox);                               // 부모 Control에 TextBox를 추가한다.
            return textBox;                                             // TextBox 참조를 반환한다.
        }

        // 함수명: CreateLabel
        // 목적 및 기능: 지정 위치의 Label Control을 생성한다.
        // 입력 변수: text - 표시 문자열, x/y/width - 위치와 폭
        // 출력 변수: 없음
        // 리턴 값: Label Control
        // change(add)-hyungchul-20260503-2335
        private static Label CreateLabel(string text, int x, int y, int width)
        {
            Label label = new Label();                                  // Label을 생성한다.
            label.Text = text;                                          // 표시 문자열을 설정한다.
            label.SetBounds(x, y, width, 22);                           // 위치와 크기를 설정한다.
            label.TextAlign = ContentAlignment.MiddleLeft;              // 텍스트를 왼쪽 가운데로 정렬한다.
            return label;                                               // Label을 반환한다.
        }

        // 함수명: CreateTextBox
        // 목적 및 기능: 지정 위치의 TextBox Control을 생성한다.
        // 입력 변수: text - 초기 문자열, x/y/width - 위치와 폭, readOnly - 읽기 전용 여부
        // 출력 변수: 없음
        // 리턴 값: TextBox Control
        // change(add)-hyungchul-20260503-2335
        private static TextBox CreateTextBox(string text, int x, int y, int width, bool readOnly)
        {
            TextBox textBox = new TextBox();                            // TextBox를 생성한다.
            textBox.Text = text;                                        // 초기 문자열을 설정한다.
            textBox.ReadOnly = readOnly;                                // 읽기 전용 여부를 설정한다.
            textBox.SetBounds(x, y, width, 24);                         // 위치와 크기를 설정한다.
            return textBox;                                             // TextBox를 반환한다.
        }

        // 함수명: CreateButton
        // 목적 및 기능: 지정 위치의 Button Control을 생성한다.
        // 입력 변수: text - 버튼 문자열, x/y/width/height - 위치와 크기, handler - Click Event Handler
        // 출력 변수: 없음
        // 리턴 값: Button Control
        // change(add)-hyungchul-20260503-2335
        private static Button CreateButton(string text, int x, int y, int width, int height, EventHandler handler)
        {
            Button button = new Button();                               // Button을 생성한다.
            button.Text = text;                                         // 버튼 문자열을 설정한다.
            button.SetBounds(x, y, width, height);                      // 위치와 크기를 설정한다.
            button.Click += handler;                                    // Click Event를 연결한다.
            return button;                                              // Button을 반환한다.
        }

        // 함수명: CreateCheckBox
        // 목적 및 기능: 지정 위치의 CheckBox Control을 생성한다.
        // 입력 변수: text - 표시 문자열, x/y/width - 위치와 폭, isChecked - 초기 선택 여부
        // 출력 변수: 없음
        // 리턴 값: CheckBox Control
        // change(add)-hyungchul-20260503-2335
        private static CheckBox CreateCheckBox(string text, int x, int y, int width, bool isChecked)
        {
            CheckBox checkBox = new CheckBox();                         // CheckBox를 생성한다.
            checkBox.Text = text;                                       // 표시 문자열을 설정한다.
            checkBox.Checked = isChecked;                               // 초기 선택 상태를 설정한다.
            checkBox.SetBounds(x, y, width, 24);                        // 위치와 크기를 설정한다.
            return checkBox;                                            // CheckBox를 반환한다.
        }

        // 함수명: BtnRefresh_Click
        // 목적 및 기능: USB 장치 목록을 다시 읽는다.
        // 입력 변수: sender/e - WinForms Event 인자
        // 출력 변수: 없음
        // 리턴 값: 없음
        // change(add)-hyungchul-20260503-2335
        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            RefreshDeviceList();                                       // USB 장치 목록을 갱신한다.
        }

        // 함수명: BtnConnect_Click
        // 목적 및 기능: 선택된 FT4222 B LocID 0x1232 장치를 연결하고 Capture를 시작한다.
        // 입력 변수: sender/e - WinForms Event 인자
        // 출력 변수: 없음
        // 리턴 값: 없음
        // change(add)-hyungchul-20260503-2335
        private void BtnConnect_Click(object sender, EventArgs e)
        {
            try                                                        // 연결 중 오류를 UI에 표시하기 위한 보호 구문이다.
            {
                FtDeviceInfo selected = _cmbDevices.SelectedItem as FtDeviceInfo; // 선택된 장치 객체를 얻는다.
                if (selected == null)                                  // 선택 장치가 없는지 검사한다.
                {
                    MessageBox.Show("USB 장치를 선택해 주세요.", "FT4222", MessageBoxButtons.OK, MessageBoxIcon.Warning); // 사용자에게 선택을 요청한다.
                    return;                                            // 연결을 중단한다.
                }

                UInt32 targetLocId = ParseLocIdFromTextBox();          // Target LocID를 Hex로 읽는다.
                List<GPIO_Port> ports = GetSelectedPorts();            // 선택된 GPIO Pin 목록을 얻는다.
                HimaxSpiMode spiMode = GetSelectedSpiMode();           // change(add)-hyungchul-20260504-1425: UI에서 선택한 SPI Mode를 얻는다.
                _controller.Connect(selected.LocId, targetLocId, ports, spiMode); // change(add)-hyungchul-20260504-1425: 선택 SPI Mode로 FT4222를 연결하고 초기화한다.
                SetConnectedUiState(true);                             // UI를 연결 상태로 변경한다.
                StartCaptureInternal();                                // 연결 직후 Capture를 시작한다.
            }
            catch (Exception ex)                                       // 연결 오류를 처리한다.
            {
                AppendLog("Connect 실패: " + ex.Message);             // 로그에 오류를 기록한다.
                MessageBox.Show(ex.Message, "Connect 실패", MessageBoxButtons.OK, MessageBoxIcon.Error); // 오류 메시지를 표시한다.
                SetConnectedUiState(false);                            // UI를 미연결 상태로 되돌린다.
            }
        }

        // 함수명: BtnDisconnect_Click
        // 목적 및 기능: Capture를 중지하고 FT4222 연결을 해제한다.
        // 입력 변수: sender/e - WinForms Event 인자
        // 출력 변수: 없음
        // 리턴 값: 없음
        // change(add)-hyungchul-20260503-2335
        private void BtnDisconnect_Click(object sender, EventArgs e)
        {
            _controller.Disconnect();                                  // Controller 연결을 해제한다.
            _captureRunning = false;                                   // Capture 상태 Flag를 해제한다.
            SetConnectedUiState(false);                                // UI를 미연결 상태로 변경한다.
            AppendLog("FT4222 연결 해제 완료");                       // 로그를 기록한다.
        }

        // 함수명: BtnStart_Click
        // 목적 및 기능: Capture를 수동으로 시작한다.
        // 입력 변수: sender/e - WinForms Event 인자
        // 출력 변수: 없음
        // 리턴 값: 없음
        // change(add)-hyungchul-20260503-2335
        private void BtnStart_Click(object sender, EventArgs e)
        {
            StartCaptureInternal();                                    // Capture 시작 공통 함수를 호출한다.
        }

        // 함수명: BtnStop_Click
        // 목적 및 기능: Capture를 수동으로 중지한다.
        // 입력 변수: sender/e - WinForms Event 인자
        // 출력 변수: 없음
        // 리턴 값: 없음
        // change(add)-hyungchul-20260503-2335
        private void BtnStop_Click(object sender, EventArgs e)
        {
            _controller.StopCapture();                                 // Controller Capture를 중지한다.
            _captureRunning = false;                                   // Capture 상태 Flag를 해제한다.
            _btnStart.Enabled = _controller.IsConnected;               // 연결 상태이면 Start 버튼을 활성화한다.
            _btnStop.Enabled = false;                                  // Stop 버튼을 비활성화한다.
        }

        // 함수명: BtnBrowseFolder_Click
        // 목적 및 기능: 저장 폴더 선택 Dialog를 표시한다.
        // 입력 변수: sender/e - WinForms Event 인자
        // 출력 변수: 없음
        // 리턴 값: 없음
        // change(add)-hyungchul-20260503-2335
        private void BtnBrowseFolder_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog dialog = new FolderBrowserDialog()) // Folder 선택 Dialog를 생성한다.
            {
                dialog.Description = "이미지 저장 폴더를 선택하세요."; // Dialog 안내 문구를 설정한다.
                dialog.SelectedPath = _txtSaveFolder.Text;             // 현재 저장 경로를 기본 선택으로 설정한다.
                if (dialog.ShowDialog(this) == DialogResult.OK)        // 사용자가 OK를 눌렀는지 검사한다.
                {
                    _txtSaveFolder.Text = dialog.SelectedPath;         // 선택한 폴더를 TextBox에 반영한다.
                }
            }
        }

        // 함수명: CommonCheckBox_CheckedChanged
        // 목적 및 기능: 모든 CheckBox 변경 시 선택/해제 메시지를 표시하고 필요한 설정을 재적용한다.
        // 입력 변수: sender/e - WinForms Event 인자
        // 출력 변수: 없음
        // 리턴 값: 없음
        // change(add)-hyungchul-20260503-2335
        private void CommonCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (!_uiReady)                                             // 초기 UI 구성 중인지 검사한다.
            {
                return;                                                // 초기 설정 중에는 메시지를 띄우지 않는다.
            }
            CheckBox checkBox = sender as CheckBox;                    // Event Sender를 CheckBox로 변환한다.
            if (checkBox == null)                                      // 변환 실패 여부를 검사한다.
            {
                return;                                                // CheckBox가 아니면 종료한다.
            }

            string message = checkBox.Text + (checkBox.Checked ? " 선택됨" : " 해제됨"); // 요구 조건대로 선택/해제 메시지를 만든다.
            AppendLog(message);                                        // 로그에 메시지를 기록한다.
            MessageBox.Show(this, message, "CheckBox 상태 변경", MessageBoxButtons.OK, MessageBoxIcon.Information); // 사용자에게 메시지를 표시한다.

            if (checkBox == _chkPin13 || checkBox == _chkPin14 || checkBox == _chkPin15 || checkBox == _chkPin16) // GPIO 선택 CheckBox인지 검사한다.
            {
                ApplyGpioSelectionAfterChange();                       // GPIO 설정과 Capture를 갱신한다.
            }
            else if (checkBox == _chkUseEventNotification && _controller.IsConnected && _captureRunning) // Event 방식 변경인지 검사한다.
            {
                StartCaptureInternal();                                // Capture Loop를 새 설정으로 재시작한다.
            }
            else if (checkBox == _chkSaveImage && checkBox.Checked)    // 자동 저장을 켠 경우인지 검사한다.
            {
                Directory.CreateDirectory(_txtSaveFolder.Text);        // 저장 폴더를 미리 생성한다.
            }
        }

        // 함수명: TxtWidthHeight_TextChanged
        // 목적 및 기능: Width/Height TextBox 값을 내부 변수에 반영한다.
        // 입력 변수: sender/e - WinForms Event 인자
        // 출력 변수: 없음
        // 리턴 값: 없음
        // change(add)-hyungchul-20260503-2335
        private void TxtWidthHeight_TextChanged(object sender, EventArgs e)
        {
            int width;                                                 // 파싱된 Width 변수다.
            int height;                                                // 파싱된 Height 변수다.
            if (int.TryParse(_txtWidth.Text.Trim(), out width) && width > 0) // Width가 유효한지 검사한다.
            {
                _frameWidth = width;                                   // 내부 Width 값을 갱신한다.
            }
            if (int.TryParse(_txtHeight.Text.Trim(), out height) && height > 0) // Height가 유효한지 검사한다.
            {
                _frameHeight = height;                                 // 내부 Height 값을 갱신한다.
            }
        }

        // 함수명: RefreshDeviceList
        // 목적 및 기능: FT4222H 장치 목록을 읽어 ComboBox에 표시하고 Target LocID를 기본 선택한다.
        // 입력 변수: 없음
        // 출력 변수: 없음
        // 리턴 값: 없음
        // change(add)-hyungchul-20260503-2335
        private void RefreshDeviceList()
        {
            try                                                        // 장치 열거 오류를 처리한다.
            {
                UInt32 targetLocId = ParseLocIdFromTextBox();          // Target LocID를 읽는다.
                List<FtDeviceInfo> devices = _controller.GetDeviceList(); // Controller를 통해 장치 목록을 얻는다.
                _cmbDevices.Items.Clear();                             // 기존 ComboBox 항목을 지운다.
                int targetIndex = -1;                                  // Target LocID 항목 위치를 초기화한다.

                for (int index = 0; index < devices.Count; index++)    // 감지된 장치 목록을 순회한다.
                {
                    FtDeviceInfo info = devices[index];                // 현재 장치 정보를 얻는다.
                    if (info.ID == Ft4222Native.Ft4222VidPid)          // FT4222H VID/PID인지 검사한다.
                    {
                        int addedIndex = _cmbDevices.Items.Add(info);  // ComboBox에 FT4222H 장치를 추가한다.
                        AppendLog("Find USB: " + info.ToString());     // 장치 발견 로그를 기록한다.
                        if (info.LocId == targetLocId)                 // Target LocID와 일치하는지 검사한다.
                        {
                            targetIndex = addedIndex;                  // Target 항목 위치를 저장한다.
                        }
                    }
                    else                                               // FT4222H가 아닌 장치다.
                    {
                        AppendLog("Skip USB: " + info.ToString());     // Skip 로그를 기록한다.
                    }
                }

                if (_cmbDevices.Items.Count > 0)                       // ComboBox 항목이 있는지 검사한다.
                {
                    _cmbDevices.SelectedIndex = targetIndex >= 0 ? targetIndex : 0; // Target LocID를 우선 선택한다.
                    _btnConnect.Enabled = true;                        // Connect 버튼을 활성화한다.
                }
                else                                                   // FT4222H 장치가 없는 경우다.
                {
                    _btnConnect.Enabled = false;                       // Connect 버튼을 비활성화한다.
                    AppendLog("FT4222H 장치를 찾지 못했습니다.");     // 미발견 로그를 기록한다.
                }
            }
            catch (Exception ex)                                       // 장치 목록 갱신 오류를 처리한다.
            {
                AppendLog("USB Refresh 실패: " + ex.Message);         // 오류 로그를 기록한다.
                MessageBox.Show(ex.Message, "USB Refresh 실패", MessageBoxButtons.OK, MessageBoxIcon.Error); // 오류 메시지를 표시한다.
            }
        }

        // 함수명: StartCaptureInternal
        // 목적 및 기능: 현재 GPIO/Event 설정으로 Capture를 시작한다.
        // 입력 변수: 없음
        // 출력 변수: 없음
        // 리턴 값: 없음
        // change(add)-hyungchul-20260503-2335
        private void StartCaptureInternal()
        {
            try                                                        // Capture 시작 오류를 처리한다.
            {
                List<GPIO_Port> ports = GetSelectedPorts();            // 선택 GPIO 목록을 얻는다.
                int spiReadDelayMs = GetSpiReadDelayMs();              // change(add)-hyungchul-20260504-1425: UI에서 Rising Edge 후 SPI Read 지연 시간을 얻는다.
                _controller.StartCapture(ports, _chkUseEventNotification.Checked, GetCurrentFrameSize, spiReadDelayMs); // change(add)-hyungchul-20260504-1425: SPI Read 지연 시간을 포함해 Controller Capture를 시작한다.
                _captureRunning = ports.Count > 0;                     // 선택 Pin이 있으면 Capture 실행 상태로 기록한다.
                _btnStart.Enabled = false;                             // 실행 중에는 Start 버튼을 비활성화한다.
                _btnStop.Enabled = _captureRunning;                    // 실행 중이면 Stop 버튼을 활성화한다.
            }
            catch (Exception ex)                                       // Capture 시작 오류를 처리한다.
            {
                AppendLog("Capture 시작 실패: " + ex.Message);        // 오류 로그를 기록한다.
                MessageBox.Show(ex.Message, "Capture 시작 실패", MessageBoxButtons.OK, MessageBoxIcon.Error); // 오류 메시지를 표시한다.
            }
        }

        // 함수명: ApplyGpioSelectionAfterChange
        // 목적 및 기능: GPIO CheckBox 변경 후 GPIO 방향/Trigger를 재설정하고 Capture를 재시작한다.
        // 입력 변수: 없음
        // 출력 변수: 없음
        // 리턴 값: 없음
        // change(add)-hyungchul-20260503-2335
        private void ApplyGpioSelectionAfterChange()
        {
            if (!_controller.IsConnected)                              // 연결 상태인지 검사한다.
            {
                return;                                                // 연결 전이면 설정하지 않는다.
            }
            try                                                        // GPIO 재설정 오류를 처리한다.
            {
                List<GPIO_Port> ports = GetSelectedPorts();            // 선택 GPIO 목록을 얻는다.
                _controller.ConfigureGpio(ports);                      // GPIO 방향과 Trigger를 재설정한다.
                if (_captureRunning)                                   // Capture가 실행 중인지 검사한다.
                {
                    StartCaptureInternal();                            // 새 GPIO 설정으로 Capture를 재시작한다.
                }
            }
            catch (Exception ex)                                       // GPIO 재설정 오류를 처리한다.
            {
                AppendLog("GPIO 설정 적용 실패: " + ex.Message);      // 오류 로그를 기록한다.
                MessageBox.Show(ex.Message, "GPIO 설정 적용 실패", MessageBoxButtons.OK, MessageBoxIcon.Error); // 오류 메시지를 표시한다.
            }
        }

        // 함수명: GetSelectedPorts
        // 목적 및 기능: UI CheckBox 상태를 GPIO_Port 목록으로 변환한다.
        // 입력 변수: 없음
        // 출력 변수: 없음
        // 리턴 값: 선택된 GPIO_Port 목록
        // change(add)-hyungchul-20260503-2335
        private List<GPIO_Port> GetSelectedPorts()
        {
            List<GPIO_Port> ports = new List<GPIO_Port>();             // 결과 목록을 생성한다.
            if (_chkPin13.Checked)                                     // Pin13 선택 상태를 검사한다.
            {
                ports.Add(GPIO_Port.GPIO_PORT0);                       // GPIO0을 추가한다.
            }
            if (_chkPin14.Checked)                                     // Pin14 선택 상태를 검사한다.
            {
                ports.Add(GPIO_Port.GPIO_PORT1);                       // GPIO1을 추가한다.
            }
            if (_chkPin15.Checked)                                     // Pin15 선택 상태를 검사한다.
            {
                ports.Add(GPIO_Port.GPIO_PORT2);                       // GPIO2를 추가한다.
            }
            if (_chkPin16.Checked)                                     // Pin16 선택 상태를 검사한다.
            {
                ports.Add(GPIO_Port.GPIO_PORT3);                       // GPIO3을 추가한다.
            }
            return ports;                                              // 선택 목록을 반환한다.
        }

        // 함수명: GetCurrentFrameSize
        // 목적 및 기능: Capture Worker가 사용할 현재 Width/Height를 반환한다.
        // 입력 변수: 없음
        // 출력 변수: 없음
        // 리턴 값: FrameSize 구조체
        // change(add)-hyungchul-20260503-2335
        private FrameSize GetCurrentFrameSize()
        {
            return new FrameSize(_frameWidth, _frameHeight);           // volatile 내부 값을 FrameSize로 반환한다.
        }

        // 함수명: GetSelectedSpiMode
        // 목적 및 기능: SPI Mode ComboBox 선택 값을 HimaxSpiMode Enum으로 변환한다.
        // 입력 변수: 없음
        // 출력 변수: 없음
        // 리턴 값: 선택된 HimaxSpiMode
        // change(add)-hyungchul-20260504-1425
        private HimaxSpiMode GetSelectedSpiMode()
        {
            if (_cmbSpiMode == null)                                    // ComboBox가 아직 생성되지 않았는지 검사한다.
            {
                return HimaxSpiMode.Mode1;                              // 기본값으로 Mode1을 반환한다.
            }
            switch (_cmbSpiMode.SelectedIndex)                          // 선택 Index를 검사한다.
            {
                case 0:                                                  // 첫 번째 항목인지 검사한다.
                    return HimaxSpiMode.Mode0;                           // Mode0을 반환한다.
                case 2:                                                  // 세 번째 항목인지 검사한다.
                    return HimaxSpiMode.Mode2;                           // Mode2를 반환한다.
                case 3:                                                  // 네 번째 항목인지 검사한다.
                    return HimaxSpiMode.Mode3;                           // Mode3를 반환한다.
                case 1:                                                  // 두 번째 항목인지 검사한다.
                default:                                                 // 기본값이다.
                    return HimaxSpiMode.Mode1;                           // Mode1을 반환한다.
            }
        }

        // 함수명: GetSpiReadDelayMs
        // 목적 및 기능: SPI Read Delay TextBox 값을 ms 단위 정수로 파싱한다.
        // 입력 변수: 없음
        // 출력 변수: 없음
        // 리턴 값: 0~1000 범위로 보정된 지연 시간 ms
        // change(add)-hyungchul-20260504-1425
        private int GetSpiReadDelayMs()
        {
            string text = _txtSpiReadDelayMs == null ? "50" : _txtSpiReadDelayMs.Text.Trim(); // TextBox 문자열을 얻는다.
            int value;                                                // 파싱 결과 변수다.
            if (!int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out value)) // 정수 파싱을 시도한다.
            {
                value = 50;                                           // 실패하면 50ms를 사용한다.
            }
            if (value < 0)                                            // 음수인지 검사한다.
            {
                value = 0;                                            // 0으로 보정한다.
            }
            if (value > 1000)                                         // 과도한 지연인지 검사한다.
            {
                value = 1000;                                         // 1000ms로 제한한다.
            }
            return value;                                             // 보정된 지연 시간을 반환한다.
        }

        // 함수명: ParseLocIdFromTextBox
        // 목적 및 기능: Target LocID TextBox 값을 Hex 숫자로 파싱한다.
        // 입력 변수: 없음
        // 출력 변수: 없음
        // 리턴 값: UInt32 LocID
        // change(add)-hyungchul-20260503-2335
        private UInt32 ParseLocIdFromTextBox()
        {
            string text = _txtTargetLocId == null ? "1232" : _txtTargetLocId.Text.Trim(); // TextBox 문자열을 얻는다.
            if (text.StartsWith("0x", StringComparison.OrdinalIgnoreCase)) // 0x Prefix가 있는지 검사한다.
            {
                text = text.Substring(2);                              // 0x Prefix를 제거한다.
            }
            UInt32 value;                                              // 파싱 결과 변수다.
            if (!UInt32.TryParse(text, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out value)) // Hex 파싱을 시도한다.
            {
                value = 0x1232;                                        // 실패하면 기본 LocID 0x1232를 사용한다.
            }
            return value;                                              // LocID 값을 반환한다.
        }

        // 함수명: Controller_LogGenerated
        // 목적 및 기능: Background Thread 로그를 UI Log TextBox에 표시한다.
        // 입력 변수: sender - Event 발생 객체, text - 로그 문자열
        // 출력 변수: 없음
        // 리턴 값: 없음
        // change(add)-hyungchul-20260503-2335
        private void Controller_LogGenerated(object sender, string text)
        {
            AppendLog(text);                                           // 공통 Log 표시 함수를 호출한다.
        }

        // 함수명: Controller_FrameReceived
        // 목적 및 기능: Background Thread에서 수신한 Frame을 UI Thread에서 표시하도록 전달한다.
        // 입력 변수: sender - Event 발생 객체, e - Frame 수신 Event Args
        // 출력 변수: 없음
        // 리턴 값: 없음
        // change(add)-hyungchul-20260503-2335
        private void Controller_FrameReceived(object sender, HimaxFrameReceivedEventArgs e)
        {
            if (IsDisposed || !IsHandleCreated)                        // Form이 이미 닫혔는지 검사한다.
            {
                return;                                                // 닫힌 상태이면 처리하지 않는다.
            }
            BeginInvoke(new Action(delegate                            // UI Thread에서 Frame을 처리한다.
            {
                DisplayFrame(e);                                       // Frame 표시 함수를 호출한다.
            }));
        }

        // 함수명: DisplayFrame
        // 목적 및 기능: Header 정보를 표시하고 Payload를 Viewer에 표시하며 필요 시 저장 Queue에 넣는다.
        // 입력 변수: e - Frame 수신 Event Args
        // 출력 변수: 없음
        // 리턴 값: 없음
        // change(add)-hyungchul-20260503-2335
        private void DisplayFrame(HimaxFrameReceivedEventArgs e)
        {
            HimaxFrame frame = e.Frame;                                // Frame 객체를 얻는다.
            UpdateHeaderUi(frame.Header);                              // Header 정보 UI를 갱신한다.
            _txtHeaderDebug.Text = frame.Header.ToDebugText();         // Header Debug TextBox를 갱신한다.

            if (_chkSaveImage.Checked && frame.Header.Type == HimaxImageType.Jpeg) // 자동 저장이 켜진 JPEG인지 검사한다.
            {
                // change(add)-hyungchul-20260505-0135 시작: Viewer에서 보정해 표시한 JPEG와 동일한 보정 Byte를 저장하도록 수정한다.
                try                                                    // JPEG 보정 실패가 Viewer 표시를 막지 않도록 저장만 보호한다.
                {
                    string jpegPath = BuildSavePath(frame, "jpg");    // JPEG 저장 경로를 생성한다.
                    byte[] normalizedJpeg = HimaxImageConverter.NormalizeJpegForFile(frame.Payload); // SOI/EOI 기준으로 저장 가능한 JPEG Byte를 만든다.
                    _imageSaver.TryEnqueueJpeg(normalizedJpeg, jpegPath); // 보정된 JPEG Byte 저장을 Queue에 등록한다.
                }
                catch (Exception ex)                                   // 저장용 JPEG 보정 실패를 처리한다.
                {
                    AppendLog("JPEG 저장 보정 실패: " + ex.Message);  // 저장 실패 원인을 로그로 기록한다.
                }
                // change(add)-hyungchul-20260505-0135 끝
            }

            Bitmap bitmap = null;                                      // Viewer에 사용할 Bitmap 변수다.
            try                                                        // Decode/변환 오류를 처리한다.
            {
                bitmap = HimaxImageConverter.CreateBitmap(frame, e.FrameSize.Width, e.FrameSize.Height); // Payload를 Bitmap으로 변환한다.
            }
            catch (Exception ex)                                       // 이미지 변환 오류를 처리한다.
            {
                AppendLog("이미지 표시 변환 실패: " + ex.Message);    // 변환 실패 로그를 기록한다.
                return;                                                // 표시를 중단한다.
            }

            if (_chkSaveImage.Checked && frame.Header.Type == HimaxImageType.Yuv420p) // 자동 저장이 켜진 YUV420P인지 검사한다.
            {
                string pngPath = BuildSavePath(frame, "png");         // PNG 저장 경로를 생성한다.
                Bitmap bitmapForSaving = (Bitmap)bitmap.Clone();       // Viewer Bitmap과 별개로 저장용 Bitmap을 복제한다.
                _imageSaver.TryEnqueuePng(bitmapForSaving, pngPath);   // PNG 저장 작업을 Queue에 등록한다.
            }

            Image oldImage = _pictureViewer.Image;                     // 이전 Viewer 이미지를 보관한다.
            _pictureViewer.Image = bitmap;                             // 새 이미지를 Viewer에 표시한다.
            if (oldImage != null)                                      // 이전 이미지가 있는지 검사한다.
            {
                oldImage.Dispose();                                    // 이전 이미지를 해제하여 장시간 실행 메모리 증가를 방지한다.
            }
        }

        // 함수명: UpdateHeaderUi
        // 목적 및 기능: Header 계산 결과를 UI TextBox에 표시한다.
        // 입력 변수: header - 파싱된 Himax Header
        // 출력 변수: 없음
        // 리턴 값: 없음
        // change(add)-hyungchul-20260503-2335
        private void UpdateHeaderUi(HimaxHeader header)
        {
            _infoType.Text = header.GetTypeDisplayText();              // Type 정보를 표시한다.
            _infoSize.Text = header.JpegDataSize.ToString(CultureInfo.InvariantCulture) + " bytes"; // Data Size를 표시한다.
            _infoIllumi.Text = header.Illumination.ToString(CultureInfo.InvariantCulture); // Illumi 값을 표시한다.
            _infoSimi.Text = header.Similarity.ToString(CultureInfo.InvariantCulture); // Similarity 값을 표시한다.
            _infoScene.Text = header.Scene.ToString(CultureInfo.InvariantCulture); // Scene 값을 표시한다.
            _infoOccl.Text = header.OcclusionProbability.ToString(CultureInfo.InvariantCulture); // Occlusion 값을 표시한다.
            _infoBlur.Text = header.BlurValue.ToString(CultureInfo.InvariantCulture); // Blur 값을 표시한다.
            _infoExposure.Text = header.ExposureTimeMs.ToString("0.###", CultureInfo.InvariantCulture); // Exposure Time을 표시한다.
            _infoAnalogGain.Text = header.AnalogGain.ToString(CultureInfo.InvariantCulture); // Analog Gain을 표시한다.
            _infoDigitalGain.Text = header.DigitalGain.ToString("0.###", CultureInfo.InvariantCulture); // Digital Gain을 표시한다.
        }

        // 함수명: BuildSavePath
        // 목적 및 기능: Frame Header 정보를 포함한 저장 파일 전체 경로를 만든다.
        // 입력 변수: frame - 저장할 Frame, extensionWithoutDot - jpg 또는 png
        // 출력 변수: 없음
        // 리턴 값: 저장 파일 전체 경로
        // change(add)-hyungchul-20260503-2335
        private string BuildSavePath(HimaxFrame frame, string extensionWithoutDot)
        {
            string folder = _txtSaveFolder.Text.Trim();                // 저장 Folder 문자열을 얻는다.
            if (string.IsNullOrEmpty(folder))                          // Folder가 비어 있는지 검사한다.
            {
                folder = Path.Combine(Application.StartupPath, "Images"); // 비어 있으면 기본 Images 폴더를 사용한다.
                _txtSaveFolder.Text = folder;                          // UI TextBox에도 기본 값을 반영한다.
            }
            string fileName = frame.Header.CreateSaveFileName(frame.ReceivedTime, extensionWithoutDot); // Header 기반 파일명을 생성한다.
            return Path.Combine(folder, fileName);                     // Folder와 파일명을 결합해 전체 경로를 반환한다.
        }

        // 함수명: SetConnectedUiState
        // 목적 및 기능: 연결 상태에 따라 버튼 활성화 상태를 갱신한다.
        // 입력 변수: connected - 연결 여부
        // 출력 변수: 없음
        // 리턴 값: 없음
        // change(add)-hyungchul-20260503-2335
        private void SetConnectedUiState(bool connected)
        {
            _cmbDevices.Enabled = !connected;                          // 연결 중에는 장치 선택을 막는다.
            _btnRefresh.Enabled = !connected;                          // 연결 중에는 Refresh를 막는다.
            _btnConnect.Enabled = !connected && _cmbDevices.Items.Count > 0; // 미연결이고 장치가 있을 때 Connect를 허용한다.
            _btnDisconnect.Enabled = connected;                        // 연결 중이면 Disconnect를 허용한다.
            _btnStart.Enabled = connected && !_captureRunning;         // 연결 중이고 Capture가 멈췄을 때 Start를 허용한다.
            _btnStop.Enabled = connected && _captureRunning;           // 연결 중이고 Capture가 실행 중일 때 Stop을 허용한다.
            // change(add)-hyungchul-20260504-1425 시작: SPI Mode는 Connect 시점에 적용되므로 연결 중에는 변경하지 못하도록 한다.
            if (_cmbSpiMode != null)                                     // SPI Mode ComboBox 생성 여부를 검사한다.
            {
                _cmbSpiMode.Enabled = !connected;                        // 연결 중에는 SPI Mode 변경을 막는다.
            }
            // change(add)-hyungchul-20260504-1425 끝
        }

        // 함수명: AppendLog
        // 목적 및 기능: UI Thread 안전하게 로그를 TextBox에 추가하고 과도한 로그 길이를 제한한다.
        // 입력 변수: text - 로그 문자열
        // 출력 변수: 없음
        // 리턴 값: 없음
        // change(add)-hyungchul-20260503-2335
        private void AppendLog(string text)
        {
            if (_txtLog == null)                                       // Log TextBox 생성 여부를 검사한다.
            {
                return;                                                // 아직 생성되지 않았으면 종료한다.
            }
            if (InvokeRequired)                                        // 현재 Thread가 UI Thread인지 검사한다.
            {
                BeginInvoke(new Action<string>(AppendLog), text);      // UI Thread에서 다시 호출한다.
                return;                                                // 현재 Thread 처리를 종료한다.
            }

            string line = string.Format("[{0}] : {1}{2}", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture), text, Environment.NewLine); // Timestamp 포함 로그 한 줄을 만든다.
            _txtLog.AppendText(line);                                  // Log TextBox 끝에 로그를 추가한다.
            if (_txtLog.TextLength > MaxLogTextLength)                 // 로그 길이가 제한을 넘었는지 검사한다.
            {
                string current = _txtLog.Text;                         // 현재 로그 문자열을 가져온다.
                int keepStart = Math.Max(0, current.Length - (MaxLogTextLength / 2)); // 뒤쪽 절반만 남길 시작 위치를 계산한다.
                _txtLog.Text = current.Substring(keepStart);           // 오래된 로그를 제거한다.
                _txtLog.SelectionStart = _txtLog.TextLength;           // Caret을 끝으로 이동한다.
                _txtLog.ScrollToCaret();                               // 최신 로그가 보이도록 스크롤한다.
            }
        }

        // 함수명: OnFormClosing
        // 목적 및 기능: Form 종료 시 Native 핸들과 저장 Worker, Viewer 이미지를 해제한다.
        // 입력 변수: e - Form Closing Event Args
        // 출력 변수: 없음
        // 리턴 값: 없음
        // change(add)-hyungchul-20260503-2335
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _controller.Dispose();                                     // FT4222 Controller 리소스를 해제한다.
            _imageSaver.Dispose();                                     // Image Saver Worker를 종료한다.
            if (_pictureViewer != null && _pictureViewer.Image != null) // Viewer 이미지가 있는지 검사한다.
            {
                _pictureViewer.Image.Dispose();                        // Viewer 이미지를 해제한다.
                _pictureViewer.Image = null;                           // PictureBox 참조를 제거한다.
            }
            base.OnFormClosing(e);                                     // 기본 Form 종료 처리를 호출한다.
        }
    }
}
