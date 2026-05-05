// 파일명: Ft4222Controller.cs
// 목적: FT4222H SPI/GPIO 제어와 Himax DSP Frame 수신 흐름을 담당한다.
// 기능: LocID 0x1232 선택 검증, SPI Master 선택 Mode 15MHz 초기화, GPIO Rising Edge 감시, Event Notification 기반 대기, Header+Payload SPI Read를 제공한다.
// change(add)-hyungchul-20260503-2335

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HimaxDspFt4222Viewer
{
    internal delegate FrameSize FrameSizeProvider();                  // Capture Thread가 UI 설정 해상도를 읽기 위한 Delegate다.

    internal enum HimaxSpiMode
    {
        Mode0 = 0,                                                       // change(add)-hyungchul-20260504-1425: CPOL=0, CPHA=0 설정이다.
        Mode1 = 1,                                                       // change(add)-hyungchul-20260504-1425: CPOL=0, CPHA=1 설정이다.
        Mode2 = 2,                                                       // change(add)-hyungchul-20260504-1425: CPOL=1, CPHA=0 설정이다.
        Mode3 = 3                                                        // change(add)-hyungchul-20260504-1425: CPOL=1, CPHA=1 설정이다.
    }

    internal struct FrameSize
    {
        public int Width;                                             // 현재 Width 설정 값이다.
        public int Height;                                            // 현재 Height 설정 값이다.

        // 함수명: FrameSize
        // 목적 및 기능: Width/Height 값을 보관하는 구조체를 생성한다.
        // 입력 변수: width - 이미지 폭, height - 이미지 높이
        // 출력 변수: 없음
        // 리턴 값: 생성자이므로 없음
        // change(add)-hyungchul-20260503-2335
        public FrameSize(int width, int height)
        {
            Width = width;                                             // Width 값을 저장한다.
            Height = height;                                           // Height 값을 저장한다.
        }
    }

    internal sealed class HimaxFrameReceivedEventArgs : EventArgs
    {
        public HimaxFrame Frame { get; private set; }                 // 수신된 Frame 객체다.
        public FrameSize FrameSize { get; private set; }              // Frame 수신 시점의 UI 해상도 설정이다.

        // 함수명: HimaxFrameReceivedEventArgs
        // 목적 및 기능: Frame 수신 Event Args를 생성한다.
        // 입력 변수: frame - 수신 Frame, frameSize - 해상도 설정
        // 출력 변수: 없음
        // 리턴 값: 생성자이므로 없음
        // change(add)-hyungchul-20260503-2335
        public HimaxFrameReceivedEventArgs(HimaxFrame frame, FrameSize frameSize)
        {
            Frame = frame;                                             // Frame을 저장한다.
            FrameSize = frameSize;                                     // 해상도 설정을 저장한다.
        }
    }

    internal sealed class Ft4222Controller : IDisposable
    {
        private readonly object _spiLock = new object();              // SPI 동시 접근을 막는 Lock 객체다.
        private IntPtr _spiHandle = IntPtr.Zero;                      // SPI Master 인터페이스 핸들이다.
        private IntPtr _gpioHandle = IntPtr.Zero;                     // GPIO 인터페이스 핸들이다.
        private UInt16 _maxTransferSize = 60000;                      // SPI Read Chunk 최대 크기다.
        private HimaxSpiMode _spiMode = HimaxSpiMode.Mode1;                // change(add)-hyungchul-20260504-1425: 현재 선택된 SPI Mode를 저장한다.
        private CancellationTokenSource _captureCts;                  // Capture Worker 종료 토큰이다.
        private Task _captureTask;                                    // Capture Worker Task다.
        private AutoResetEvent _eventWaitHandle;                      // FT_SetEventNotification에 전달할 Event 객체다.
        private int _captureBusy;                                     // 중복 SPI Read 방지 Flag다.
        private volatile bool _disposed;                              // Dispose 완료 여부다.

        public event EventHandler<HimaxFrameReceivedEventArgs> FrameReceived; // Frame 수신 Event다.
        public event EventHandler<string> LogGenerated;               // Controller Log Event다.

        public bool IsConnected                                       // 현재 FT4222 연결 상태를 제공한다.
        {
            get { return _spiHandle != IntPtr.Zero && _gpioHandle != IntPtr.Zero; } // 두 핸들이 모두 열려 있으면 연결 상태로 본다.
        }

        // 함수명: GetDeviceList
        // 목적 및 기능: 연결된 FTDI 장치 목록을 얻는다.
        // 입력 변수: 없음
        // 출력 변수: 없음
        // 리턴 값: FtDeviceInfo 목록
        // change(add)-hyungchul-20260503-2335
        public List<FtDeviceInfo> GetDeviceList()
        {
            return Ft4222Native.EnumerateDevices();                   // Native Wrapper를 통해 장치 목록을 반환한다.
        }

        // 함수명: Connect
        // 목적 및 기능: 선택된 LocID가 목표 LocID인지 검증하고 SPI/GPIO 인터페이스를 초기화한다.
        // 입력 변수: selectedLocId - ComboBox에서 선택한 LocID, targetLocId - 연결 허용 LocID, selectedPorts - Interrupt 감시 GPIO 목록, spiMode - 사용자가 선택한 SPI Mode
        // 출력 변수: 없음
        // 리턴 값: 없음
        // change(add)-hyungchul-20260503-2335
        public void Connect(UInt32 selectedLocId, UInt32 targetLocId, IList<GPIO_Port> selectedPorts, HimaxSpiMode spiMode)
        {
            ThrowIfDisposed();                                        // Dispose 이후 호출을 방지한다.
            Disconnect();                                             // 기존 연결이 있으면 먼저 해제한다.

            if (selectedLocId != targetLocId)                         // 사용자가 요구한 LocID만 허용한다.
            {
                throw new InvalidOperationException(string.Format("LocID 0x{0:X4}만 연결합니다. 현재 선택 LocID는 0x{1:X4}입니다.", targetLocId, selectedLocId)); // 잘못된 LocID 예외를 발생시킨다.
            }

            UInt32 spiLocId = CalculateSpiLocId(selectedLocId);       // Test Utility 방식으로 SPI Interface LocID를 계산한다.
            UInt32 gpioLocId = spiLocId + 1;                          // FT4222 Chip Mode0 기준 GPIO Interface LocID를 계산한다.

            RaiseLog(string.Format("Connect 요청: 선택 LocID=0x{0:X4}, SPI LocID=0x{1:X4}, GPIO LocID=0x{2:X4}", selectedLocId, spiLocId, gpioLocId)); // 연결 정보를 기록한다.

            FT4222_STATUS status = Ft4222Native.OpenByLocation(spiLocId, out _spiHandle); // SPI Interface를 연다.
            RequireOk(status, "SPI Interface Open");                 // Open 결과를 검사한다.

            try                                                       // 초기화 중 실패 시 핸들을 닫기 위한 보호 구문이다.
            {
                InitializeSpi(spiMode);                                  // change(add)-hyungchul-20260504-1425: 선택된 SPI Mode로 SPI Master 15MHz 설정을 수행한다.
                status = Ft4222Native.OpenByLocation(gpioLocId, out _gpioHandle); // GPIO Interface를 연다.
                RequireOk(status, "GPIO Interface Open");            // Open 결과를 검사한다.
                ConfigureGpio(selectedPorts);                         // GPIO 방향과 Rising Trigger를 설정한다.
                LogVersions();                                        // Driver/DLL/Chip Version을 기록한다.
                RaiseLog("FT4222 연결 및 초기화 완료");             // 연결 완료 로그를 기록한다.
            }
            catch                                                     // 중간 실패를 처리한다.
            {
                Disconnect();                                         // 열린 핸들을 정리한다.
                throw;                                                // 원래 예외를 다시 던진다.
            }
        }

        // 함수명: ConfigureGpio
        // 목적 및 기능: GPIO 방향과 Rising Edge Trigger Queue를 설정한다.
        // 입력 변수: selectedPorts - Interrupt 감시 GPIO 목록
        // 출력 변수: 없음
        // 리턴 값: 없음
        // change(add)-hyungchul-20260503-2335
        public void ConfigureGpio(IList<GPIO_Port> selectedPorts)
        {
            ThrowIfDisposed();                                        // Dispose 이후 호출을 방지한다.
            if (_gpioHandle == IntPtr.Zero)                           // GPIO 핸들이 열려 있는지 검사한다.
            {
                return;                                               // 연결 전이면 설정하지 않는다.
            }

            GPIO_Dir[] dirs = new GPIO_Dir[4];                         // GPIO0~3 방향 배열을 생성한다.
            dirs[0] = GPIO_Dir.GPIO_INPUT;                             // Pin13 GPIO0은 기본 Input으로 설정한다.
            dirs[1] = GPIO_Dir.GPIO_INPUT;                             // Pin14 GPIO1은 기본 Input으로 설정한다.
            dirs[2] = GPIO_Dir.GPIO_OUTPUT;                            // Pin15 GPIO2는 요구 조건대로 기본 Output으로 설정한다.
            dirs[3] = GPIO_Dir.GPIO_INPUT;                             // Pin16 GPIO3/WAKE_INT는 기본 Input으로 설정한다.

            if (selectedPorts != null)                                // 선택 Pin 목록이 있는지 검사한다.
            {
                for (int index = 0; index < selectedPorts.Count; index++) // 선택 Pin을 순회한다.
                {
                    dirs[(int)selectedPorts[index]] = GPIO_Dir.GPIO_INPUT; // Interrupt 감시 대상으로 선택된 Pin은 Input으로 바꾼다.
                }
            }

            FT4222_STATUS status = Ft4222Native.FT4222_GPIO_Init(_gpioHandle, dirs); // GPIO 방향을 초기화한다.
            RequireOk(status, "GPIO Init");                         // GPIO Init 결과를 검사한다.

            // change(add)-hyungchul-20260504-1305 시작: GPIO2/SUSPOUT MUX 해제 후 GPIO2 Output Write를 Non-Fatal 처리한다.
            status = Ft4222Native.FT4222_SetSuspendOut(_gpioHandle, false); // GPIO2는 SUSPOUT와 MUX되어 있으므로 SuspendOut을 끄고 일반 GPIO2로 사용한다.
            if (status != FT4222_STATUS.FT4222_OK)                    // 일부 설정에서는 이미 GPIO2로 동작하거나 미지원일 수 있으므로 연결 실패로 처리하지 않는다.
            {
                RaiseLog("FT4222_SetSuspendOut(false) 경고: " + status); // GPIO2 MUX 해제 실패를 경고 로그로 남긴다.
            }

            if (dirs[2] == GPIO_Dir.GPIO_OUTPUT)                      // Pin15가 Output 상태인지 검사한다.
            {
                status = Ft4222Native.FT4222_GPIO_Write(_gpioHandle, GPIO_Port.GPIO_PORT2, false); // Pin15 Output 기본값을 Low로 둔다.
                if (status != FT4222_STATUS.FT4222_OK)                // GPIO2 Write 실패가 이미지 수신 자체를 막지는 않도록 한다.
                {
                    RaiseLog("GPIO2 Output Low 경고: " + status + " - GPIO2가 SUSPOUT로 점유되었거나 Output 방향이 반영되지 않았을 수 있습니다. Capture는 계속 진행합니다."); // 실패 원인과 계속 진행 여부를 기록한다.
                }
            }
            // change(add)-hyungchul-20260504-1305 끝

            status = Ft4222Native.FT4222_SetWakeUpInterrupt(_gpioHandle, true); // WAKE_INT Interrupt를 활성화한다.
            if (status != FT4222_STATUS.FT4222_OK)                    // 일부 Mode에서 미지원일 수 있어 로그만 남긴다.
            {
                RaiseLog("FT4222_SetWakeUpInterrupt 경고: " + status); // 경고 로그를 기록한다.
            }

            status = Ft4222Native.FT4222_SetInterruptTrigger(_gpioHandle, GPIO_Trigger.GPIO_TRIGGER_RISING); // WAKE_INT Rising Trigger를 설정한다.
            if (status != FT4222_STATUS.FT4222_OK)                    // 일부 Mode에서 미지원일 수 있어 로그만 남긴다.
            {
                RaiseLog("FT4222_SetInterruptTrigger 경고: " + status); // 경고 로그를 기록한다.
            }

            if (selectedPorts != null)                                // 선택 Pin 목록이 있는지 검사한다.
            {
                for (int index = 0; index < selectedPorts.Count; index++) // 선택 Pin을 순회한다.
                {
                    GPIO_Port port = selectedPorts[index];             // 현재 GPIO Port를 가져온다.
                    // change(add)-hyungchul-20260504-1425 시작: GPIO3/WAKE_INT는 일반 GPIO Trigger가 아니라 WakeUp Interrupt Trigger로 처리한다.
                    if (port == GPIO_Port.GPIO_PORT3)                  // GPIO3은 FT4222_SetInterruptTrigger()에서 이미 Rising Edge를 설정했는지 검사한다.
                    {
                        RaiseLog("GPIO3/WAKE_INT는 FT4222_SetInterruptTrigger로 Rising Edge를 설정했으므로 GPIO_SetInputTrigger 호출을 생략합니다."); // GPIO3 일반 Trigger 생략 로그를 기록한다.
                        continue;                                      // GPIO3 일반 GPIO Trigger 설정을 건너뛴다.
                    }
                    // change(add)-hyungchul-20260504-1425 끝
                    status = Ft4222Native.FT4222_GPIO_SetInputTrigger(_gpioHandle, port, GPIO_Trigger.GPIO_TRIGGER_RISING); // Rising Edge Trigger Queue를 설정한다.
                    if (status != FT4222_STATUS.FT4222_OK)            // 설정 결과를 검사한다.
                    {
                        RaiseLog("GPIO " + ((int)port).ToString() + " Trigger 설정 경고: " + status); // 경고 로그를 기록한다.
                    }
                }
            }

            ClearTriggerQueues(selectedPorts);                         // 이전에 남은 Trigger Queue를 비운다.
            RaiseLog(BuildGpioDirectionLog(dirs));                     // 최종 GPIO 방향을 로그로 남긴다.
        }

        // 함수명: StartCapture
        // 목적 및 기능: GPIO Interrupt 감시 Worker를 시작한다.
        // 입력 변수: selectedPorts - 감시 GPIO 목록, useEventNotification - FT Event Notification 사용 여부, frameSizeProvider - 현재 해상도 제공 함수, spiReadyDelayMs - Rising Edge 후 SPI Read 지연 시간
        // 출력 변수: 없음
        // 리턴 값: 없음
        // change(add)-hyungchul-20260503-2335
        public void StartCapture(IList<GPIO_Port> selectedPorts, bool useEventNotification, FrameSizeProvider frameSizeProvider, int spiReadyDelayMs)
        {
            ThrowIfDisposed();                                        // Dispose 이후 호출을 방지한다.
            if (!IsConnected)                                         // 연결 상태를 검사한다.
            {
                throw new InvalidOperationException("FT4222가 연결되어 있지 않습니다."); // 미연결 예외를 발생시킨다.
            }
            StopCapture();                                            // 기존 Capture Worker가 있으면 중지한다.

            List<GPIO_Port> ports = NormalizePorts(selectedPorts);     // 선택 GPIO 목록을 중복 없이 정리한다.
            if (ports.Count == 0)                                      // 선택된 GPIO가 없는지 검사한다.
            {
                RaiseLog("선택된 GPIO Pin이 없어 Capture를 시작하지 않습니다."); // Capture 미시작 사유를 기록한다.
                return;                                               // 작업을 종료한다.
            }

            _captureCts = new CancellationTokenSource();               // 새 종료 토큰을 생성한다.
            CancellationToken token = _captureCts.Token;               // Worker에 전달할 Token을 얻는다.
            _captureTask = Task.Factory.StartNew(delegate             // LongRunning Capture Worker를 시작한다.
            {
                CaptureLoop(ports, useEventNotification, frameSizeProvider, spiReadyDelayMs, token); // change(add)-hyungchul-20260504-1425: SPI Read 지연 시간을 포함해 Capture Loop를 실행한다.
            }, token, TaskCreationOptions.LongRunning, TaskScheduler.Default); // ThreadPool과 분리된 장기 실행 Task로 실행한다.

            RaiseLog("Capture 시작: " + BuildPortListText(ports) + ", EventNotification=" + useEventNotification + ", SpiReadDelayMs=" + spiReadyDelayMs); // change(add)-hyungchul-20260504-1425: Capture 시작 로그에 SPI 지연 시간을 포함한다. // Capture 시작 로그를 기록한다.
        }

        // 함수명: StopCapture
        // 목적 및 기능: GPIO Interrupt 감시 Worker를 중지한다.
        // 입력 변수: 없음
        // 출력 변수: 없음
        // 리턴 값: 없음
        // change(add)-hyungchul-20260503-2335
        public void StopCapture()
        {
            CancellationTokenSource cts = _captureCts;                 // 현재 CTS를 지역 변수로 복사한다.
            if (cts == null)                                           // Capture가 실행 중인지 검사한다.
            {
                return;                                                // 실행 중이 아니면 종료한다.
            }
            _captureCts = null;                                        // 중복 Stop을 방지하기 위해 먼저 Null로 설정한다.
            cts.Cancel();                                              // Worker 취소를 요청한다.

            AutoResetEvent waitHandle = _eventWaitHandle;              // Event WaitHandle을 지역 변수로 복사한다.
            if (waitHandle != null)                                    // Event 대기 중인지 검사한다.
            {
                try                                                    // Dispose 중 Race 예외를 방지한다.
                {
                    waitHandle.Set();                                  // WaitOne을 깨워 Worker가 종료되도록 한다.
                }
                catch                                                  // 이미 Dispose된 경우를 무시한다.
                {
                }
            }

            try                                                        // Task 종료 대기를 보호한다.
            {
                if (_captureTask != null)                              // Task가 존재하는지 검사한다.
                {
                    _captureTask.Wait(1000);                           // 최대 1초 동안 종료를 기다린다.
                }
            }
            catch                                                      // 취소/종료 중 예외는 무시한다.
            {
            }
            finally                                                    // 항상 리소스를 정리한다.
            {
                cts.Dispose();                                         // CTS 리소스를 해제한다.
                _captureTask = null;                                   // Task 참조를 제거한다.
            }
            RaiseLog("Capture 중지");                                // Capture 중지 로그를 기록한다.
        }

        // 함수명: Disconnect
        // 목적 및 기능: Capture를 중지하고 SPI/GPIO 핸들을 닫는다.
        // 입력 변수: 없음
        // 출력 변수: 없음
        // 리턴 값: 없음
        // change(add)-hyungchul-20260503-2335
        public void Disconnect()
        {
            StopCapture();                                             // 먼저 Capture Worker를 중지한다.
            if (_spiHandle != IntPtr.Zero)                             // SPI 핸들이 열려 있는지 검사한다.
            {
                try                                                    // Native Uninitialize 예외를 방지한다.
                {
                    Ft4222Native.FT4222_SPI_Reset(_spiHandle);         // SPI 상태를 Reset한다.
                    Ft4222Native.FT4222_UnInitialize(_spiHandle);      // LibFT4222 초기화를 해제한다.
                }
                catch                                                  // 종료 중 예외를 무시한다.
                {
                }
                Ft4222Native.CloseHandle(_spiHandle);                  // D2XX 핸들을 닫는다.
                _spiHandle = IntPtr.Zero;                              // 핸들 상태를 초기화한다.
            }
            if (_gpioHandle != IntPtr.Zero)                            // GPIO 핸들이 열려 있는지 검사한다.
            {
                try                                                    // Native Uninitialize 예외를 방지한다.
                {
                    Ft4222Native.FT4222_UnInitialize(_gpioHandle);     // LibFT4222 초기화를 해제한다.
                }
                catch                                                  // 종료 중 예외를 무시한다.
                {
                }
                Ft4222Native.CloseHandle(_gpioHandle);                 // D2XX 핸들을 닫는다.
                _gpioHandle = IntPtr.Zero;                             // 핸들 상태를 초기화한다.
            }
        }

        // 함수명: InitializeSpi
        // 목적 및 기능: SPI Master를 사용자가 선택한 Mode, 15MHz, CS Active Low로 초기화한다.
        // 입력 변수: spiMode - UI에서 선택한 SPI Mode
        // 출력 변수: 없음
        // 리턴 값: 없음
        // change(add)-hyungchul-20260503-2335
        // change(add)-hyungchul-20260504-1425: SPI Mode0~Mode3 선택 옵션을 반영한다.
        private void InitializeSpi(HimaxSpiMode spiMode)
        {
            _spiMode = spiMode;                                         // 현재 SPI Mode를 멤버 변수에 저장한다.
            FT4222_SPICPOL cpol;                                        // FT4222 CPOL 설정 변수를 선언한다.
            FT4222_SPICPHA cpha;                                        // FT4222 CPHA 설정 변수를 선언한다.
            GetSpiPolarityPhase(spiMode, out cpol, out cpha);           // SPI Mode를 CPOL/CPHA로 변환한다.

            FT4222_STATUS status = Ft4222Native.FT4222_SetClock(_spiHandle, FT4222_ClockRate.SYS_CLK_60); // 시스템 클럭을 60MHz로 설정한다.
            RequireOk(status, "SPI SetClock SYS_CLK_60");             // Clock 설정 결과를 검사한다.

            status = Ft4222Native.FT4222_SPIMaster_Init(_spiHandle, FT4222_SPIMode.SPI_IO_SINGLE, FT4222_SPIClock.CLK_DIV_4, cpol, cpha, 0x01); // 60MHz/DIV4=15MHz, 선택 SPI Mode, CS0만 활성화한다.
            RequireOk(status, "SPI Master Init " + GetSpiModeDisplayText(spiMode) + " 15MHz"); // SPI Init 결과를 검사한다.

            status = Ft4222Native.FT4222_SPIMaster_SetCS(_spiHandle, SPI_ChipSelect.CS_ACTIVE_LOW); // CS Active Low를 설정한다.
            RequireOk(status, "SPI SetCS ActiveLow");                 // CS 설정 결과를 검사한다.

            status = Ft4222Native.FT4222_SPI_SetDrivingStrength(_spiHandle, SPI_DrivingStrength.DS_12MA, SPI_DrivingStrength.DS_12MA, SPI_DrivingStrength.DS_12MA); // SPI Drive 강도를 설정한다.
            if (status != FT4222_STATUS.FT4222_OK)                    // Drive 설정 실패는 치명적이지 않을 수 있다.
            {
                RaiseLog("SPI Driving Strength 설정 경고: " + status); // 경고 로그만 기록한다.
            }

            status = Ft4222Native.FT4222_SPI_ResetTransaction(_spiHandle, 0); // SPI Transaction 상태를 Reset한다.
            if (status != FT4222_STATUS.FT4222_OK)                    // Reset 결과를 검사한다.
            {
                RaiseLog("SPI ResetTransaction 경고: " + status);     // 경고 로그를 기록한다.
            }

            UInt16 nativeMax;                                          // Native 최대 전송 크기를 받을 변수다.
            status = Ft4222Native.FT4222_GetMaxTransferSize(_spiHandle, out nativeMax); // 최대 전송 크기를 읽는다.
            if (status == FT4222_STATUS.FT4222_OK && nativeMax > 0)    // 정상 값인지 검사한다.
            {
                _maxTransferSize = (UInt16)Math.Min((int)nativeMax, 60000); // UInt16 범위와 안정성을 고려해 60000으로 제한한다.
            }
            else                                                       // 읽기 실패 시 기본 값을 사용한다.
            {
                _maxTransferSize = 60000;                              // 기본 Chunk 크기를 설정한다.
            }
            RaiseLog("SPI 설정 완료: Master, " + GetSpiModeDisplayText(spiMode) + ", 15MHz, CS Active Low, MaxTransfer=" + _maxTransferSize); // 선택된 SPI Mode를 포함하여 SPI 설정 로그를 기록한다.
        }

        // 함수명: GetSpiPolarityPhase
        // 목적 및 기능: UI SPI Mode 값을 FT4222 CPOL/CPHA 값으로 변환한다.
        // 입력 변수: spiMode - Mode0~Mode3, cpol/cpha - 변환 결과 출력 변수
        // 출력 변수: cpol, cpha
        // 리턴 값: 없음
        // change(add)-hyungchul-20260504-1425
        private static void GetSpiPolarityPhase(HimaxSpiMode spiMode, out FT4222_SPICPOL cpol, out FT4222_SPICPHA cpha)
        {
            switch (spiMode)                                           // SPI Mode에 따라 분기한다.
            {
                case HimaxSpiMode.Mode1:                               // Mode1인지 검사한다.
                    cpol = FT4222_SPICPOL.CLK_IDLE_LOW;                // CPOL=0으로 설정한다.
                    cpha = FT4222_SPICPHA.CLK_TRAILING;                // CPHA=1로 설정한다.
                    return;                                            // 변환을 종료한다.
                case HimaxSpiMode.Mode2:                               // Mode2인지 검사한다.
                    cpol = FT4222_SPICPOL.CLK_IDLE_HIGH;               // CPOL=1로 설정한다.
                    cpha = FT4222_SPICPHA.CLK_LEADING;                 // CPHA=0으로 설정한다.
                    return;                                            // 변환을 종료한다.
                case HimaxSpiMode.Mode3:                               // Mode3인지 검사한다.
                    cpol = FT4222_SPICPOL.CLK_IDLE_HIGH;               // CPOL=1로 설정한다.
                    cpha = FT4222_SPICPHA.CLK_TRAILING;                // CPHA=1로 설정한다.
                    return;                                            // 변환을 종료한다.
                case HimaxSpiMode.Mode0:                               // Mode0 또는 기본값인지 검사한다.
                default:                                               // 알 수 없는 값은 Mode0으로 처리한다.
                    cpol = FT4222_SPICPOL.CLK_IDLE_LOW;                // CPOL=0으로 설정한다.
                    cpha = FT4222_SPICPHA.CLK_LEADING;                 // CPHA=0으로 설정한다.
                    return;                                            // 변환을 종료한다.
            }
        }

        // 함수명: GetSpiModeDisplayText
        // 목적 및 기능: SPI Mode를 로그에 표시할 문자열로 변환한다.
        // 입력 변수: spiMode - Mode0~Mode3
        // 출력 변수: 없음
        // 리턴 값: SPI Mode 표시 문자열
        // change(add)-hyungchul-20260504-1425
        internal static string GetSpiModeDisplayText(HimaxSpiMode spiMode)
        {
            switch (spiMode)                                           // SPI Mode에 따라 문자열을 선택한다.
            {
                case HimaxSpiMode.Mode1:                               // Mode1인지 검사한다.
                    return "Mode1(CPOL0/CPHA1)";                       // Mode1 문자열을 반환한다.
                case HimaxSpiMode.Mode2:                               // Mode2인지 검사한다.
                    return "Mode2(CPOL1/CPHA0)";                       // Mode2 문자열을 반환한다.
                case HimaxSpiMode.Mode3:                               // Mode3인지 검사한다.
                    return "Mode3(CPOL1/CPHA1)";                       // Mode3 문자열을 반환한다.
                case HimaxSpiMode.Mode0:                               // Mode0인지 검사한다.
                default:                                               // 기본값이다.
                    return "Mode0(CPOL0/CPHA0)";                       // Mode0 문자열을 반환한다.
            }
        }

        // 함수명: CaptureLoop
        // 목적 및 기능: Event Notification 또는 Trigger Queue Polling 방식으로 Interrupt를 감시한다.
        // 입력 변수: ports - 감시 GPIO 목록, useEventNotification - Event 방식 사용 여부, frameSizeProvider - 해상도 제공 함수, spiReadyDelayMs - SPI Read 지연 시간, token - 종료 토큰
        // 출력 변수: 없음
        // 리턴 값: 없음
        // change(add)-hyungchul-20260503-2335
        private void CaptureLoop(List<GPIO_Port> ports, bool useEventNotification, FrameSizeProvider frameSizeProvider, int spiReadyDelayMs, CancellationToken token)
        {
            try                                                        // Worker 전체 예외를 보호한다.
            {
                if (useEventNotification && ports.Contains(GPIO_Port.GPIO_PORT3)) // GPIO3가 선택되고 Event 방식이 요청되었는지 검사한다.
                {
                    EventNotificationLoop(ports, frameSizeProvider, spiReadyDelayMs, token); // change(add)-hyungchul-20260504-1425: FT_SetEventNotification 기반 Loop를 실행한다.
                }
                else                                                   // Event 방식을 사용할 수 없으면 Polling 방식을 사용한다.
                {
                    if (useEventNotification)                          // Event 방식 요청이 있었지만 GPIO3가 없으면 이유를 기록한다.
                    {
                        RaiseLog("Event Notification은 GPIO3/Pin16에서 가장 안정적입니다. 선택 Pin에 GPIO3가 없어 Trigger Queue Polling으로 전환합니다."); // 전환 로그를 기록한다.
                    }
                    PollingLoop(ports, frameSizeProvider, spiReadyDelayMs, token); // change(add)-hyungchul-20260504-1425: Trigger Queue Polling Loop를 실행한다.
                }
            }
            catch (OperationCanceledException)                         // 정상 취소 예외를 처리한다.
            {
            }
            catch (Exception ex)                                       // 예상치 못한 Worker 오류를 처리한다.
            {
                RaiseLog("Capture Loop 오류: " + ex.Message);         // 오류 로그를 기록한다.
            }
        }

        // 함수명: EventNotificationLoop
        // 목적 및 기능: FT_SetEventNotification과 WaitOne을 사용하여 CPU 점유율을 낮게 유지하며 GPIO3 Interrupt를 대기한다.
        // 입력 변수: ports - 감시 GPIO 목록, frameSizeProvider - 해상도 제공 함수, token - 종료 토큰
        // 출력 변수: 없음
        // 리턴 값: 없음
        // change(add)-hyungchul-20260503-2335
        private void EventNotificationLoop(List<GPIO_Port> ports, FrameSizeProvider frameSizeProvider, int spiReadyDelayMs, CancellationToken token)
        {
            using (AutoResetEvent waitHandle = new AutoResetEvent(false)) // Auto-reset Event 객체를 생성한다.
            {
                _eventWaitHandle = waitHandle;                         // StopCapture에서 깨울 수 있도록 필드에 저장한다.
                FT_STATUS ftStatus = Ft4222Native.FT_SetEventNotification(_gpioHandle, Ft4222Native.FtEventRxChar, waitHandle.SafeWaitHandle.DangerousGetHandle()); // D2XX Event 통지를 등록한다.
                if (ftStatus != FT_STATUS.FT_OK)                       // Event 등록 결과를 검사한다.
                {
                    RaiseLog("FT_SetEventNotification 실패, Polling으로 전환: " + ftStatus); // 실패 로그를 기록한다.
                    _eventWaitHandle = null;                           // Event Handle 참조를 제거한다.
                    PollingLoop(ports, frameSizeProvider, spiReadyDelayMs, token); // change(add)-hyungchul-20260504-1425: SPI Read 지연 시간을 유지하면서 Polling 방식으로 전환한다.
                    return;                                            // Event Loop를 종료한다.
                }

                RaiseLog("FT Event Notification 대기 시작: FT_EVENT_RXCHAR + GPIO3 Read/TriggerQueue 확인"); // Event 방식 시작 로그를 기록한다.
                while (!token.IsCancellationRequested)                 // 취소 전까지 반복한다.
                {
                    bool signaled = waitHandle.WaitOne(500);           // Event가 올 때까지 대기하고, 500ms마다 상태 점검한다.
                    token.ThrowIfCancellationRequested();              // 취소 요청을 즉시 반영한다.

                    if (signaled)                                      // Event가 발생했는지 검사한다.
                    {
                        UInt32 rxBytes = 0;                            // D2XX RX Queue Byte 수를 받을 변수다.
                        UInt32 txBytes = 0;                            // D2XX TX Queue Byte 수를 받을 변수다.
                        UInt32 eventDWord = 0;                         // D2XX Event 상태를 받을 변수다.
                        Ft4222Native.FT_GetStatus(_gpioHandle, ref rxBytes, ref txBytes, ref eventDWord); // Event 상태를 읽어 내부 상태를 갱신한다.
                    }

                    bool detected = ConsumeTriggerQueues(ports, signaled); // Trigger Queue 또는 GPIO3 Read로 Rising Edge를 확인한다.
                    if (detected)                                    // Interrupt가 감지되었는지 검사한다.
                    {
                        CaptureOneFrame(frameSizeProvider, spiReadyDelayMs, token);     // SPI로 Header+Payload를 읽는다.
                    }
                }
                _eventWaitHandle = null;                               // Event Loop 종료 시 참조를 제거한다.
            }
        }

        // 함수명: PollingLoop
        // 목적 및 기능: GPIO Trigger Queue를 낮은 주기로 확인하여 Interrupt를 감지한다.
        // 입력 변수: ports - 감시 GPIO 목록, frameSizeProvider - 해상도 제공 함수, token - 종료 토큰
        // 출력 변수: 없음
        // 리턴 값: 없음
        // change(add)-hyungchul-20260503-2335
        private void PollingLoop(List<GPIO_Port> ports, FrameSizeProvider frameSizeProvider, int spiReadyDelayMs, CancellationToken token)
        {
            RaiseLog("GPIO Trigger Queue Polling 시작: 5ms WaitOne 사용"); // Polling 시작 로그를 기록한다.
            while (!token.IsCancellationRequested)                    // 취소 전까지 반복한다.
            {
                bool detected = ConsumeTriggerQueues(ports, false);    // Trigger Queue에서 Rising Edge를 확인한다.
                if (detected)                                         // Interrupt가 감지되었는지 검사한다.
                {
                    CaptureOneFrame(frameSizeProvider, spiReadyDelayMs, token);         // SPI로 Header+Payload를 읽는다.
                }
                if (token.WaitHandle.WaitOne(5))                      // Thread.Sleep 대신 취소 가능한 WaitOne으로 5ms 대기한다.
                {
                    break;                                            // 취소 신호가 오면 Loop를 종료한다.
                }
            }
        }

        // 함수명: ConsumeTriggerQueues
        // 목적 및 기능: 선택된 GPIO Trigger Queue를 읽어 Rising Edge 발생 여부를 판단한다.
        // 입력 변수: ports - 감시 GPIO 목록, eventSignaled - D2XX Event가 발생했는지 여부
        // 출력 변수: 없음
        // 리턴 값: Rising Edge 감지 여부
        // change(add)-hyungchul-20260503-2335
        private bool ConsumeTriggerQueues(List<GPIO_Port> ports, bool eventSignaled)
        {
            bool detected = false;                                     // 감지 결과 Flag를 초기화한다.
            for (int index = 0; index < ports.Count; index++)          // 선택 GPIO를 순회한다.
            {
                GPIO_Port port = ports[index];                         // 현재 GPIO Port를 얻는다.
                UInt16 queueSize = 0;                                  // Trigger Queue 크기 변수다.
                FT4222_STATUS status = Ft4222Native.FT4222_GPIO_GetTriggerStatus(_gpioHandle, port, out queueSize); // Trigger Queue 상태를 읽는다.
                if (status == FT4222_STATUS.FT4222_OK && queueSize > 0) // Queue에 Event가 있는지 검사한다.
                {
                    UInt16 readSize = (UInt16)Math.Min(queueSize, (UInt16)64); // 과도한 Queue 읽기를 막기 위해 최대 64개씩 읽는다.
                    GPIO_Trigger[] events = new GPIO_Trigger[readSize]; // Trigger Event 배열을 생성한다.
                    UInt16 sizeofRead = 0;                             // 실제 읽은 개수를 받을 변수다.
                    status = Ft4222Native.FT4222_GPIO_ReadTriggerQueue(_gpioHandle, port, events, readSize, out sizeofRead); // Queue를 읽고 Clear한다.
                    if (status == FT4222_STATUS.FT4222_OK)             // Queue 읽기 결과를 검사한다.
                    {
                        for (int eventIndex = 0; eventIndex < sizeofRead; eventIndex++) // 읽은 Event를 순회한다.
                        {
                            if ((events[eventIndex] & GPIO_Trigger.GPIO_TRIGGER_RISING) == GPIO_Trigger.GPIO_TRIGGER_RISING) // Rising Edge인지 검사한다.
                            {
                                detected = true;                       // Rising Edge 감지 Flag를 설정한다.
                                RaiseLog("GPIO Rising Edge 감지: " + GetPinName(port)); // 감지 로그를 기록한다.
                            }
                        }
                    }
                }
                else if (eventSignaled && port == GPIO_Port.GPIO_PORT3) // GPIO3 Event Notification이 왔지만 Queue가 비어 있는 경우를 보완한다.
                {
                    bool value;                                        // GPIO3 현재 값을 받을 변수다.
                    status = Ft4222Native.FT4222_GPIO_Read(_gpioHandle, port, out value); // GPIO3 값을 읽고 Clear 동작을 유도한다.
                    if (status == FT4222_STATUS.FT4222_OK && value)    // GPIO3 High 값을 검사한다.
                    {
                        detected = true;                               // Interrupt 감지 Flag를 설정한다.
                        RaiseLog("GPIO3 Event Notification 감지: Pin16"); // Event 감지 로그를 기록한다.
                    }
                }
            }
            return detected;                                           // 최종 감지 여부를 반환한다.
        }

        // 함수명: CaptureOneFrame
        // 목적 및 기능: Interrupt 1회에 대해 SPI Header+Payload를 읽고 FrameReceived Event를 발생시킨다.
        // 입력 변수: frameSizeProvider - 현재 해상도 제공 함수, spiReadyDelayMs - Rising Edge 후 SPI Read 지연 시간, token - 종료 토큰
        // 출력 변수: 없음
        // 리턴 값: 없음
        // change(add)-hyungchul-20260503-2335
        private void CaptureOneFrame(FrameSizeProvider frameSizeProvider, int spiReadyDelayMs, CancellationToken token)
        {
            if (Interlocked.Exchange(ref _captureBusy, 1) == 1)        // 이미 SPI Read가 진행 중인지 검사한다.
            {
                RaiseLog("이전 Frame 수신 중이어서 이번 Interrupt를 건너뜁니다."); // 중복 수신 방지 로그를 기록한다.
                return;                                                // 중복 수신을 종료한다.
            }

            try                                                        // SPI Read와 Frame Event를 보호한다.
            {
                // change(add)-hyungchul-20260504-1425 시작: Rising Edge 직후 HimaxDSP SPI TX Buffer 준비 시간을 사용자가 조절할 수 있도록 한다.
                if (spiReadyDelayMs > 0)                               // 지연 시간이 0보다 큰지 검사한다.
                {
                    RaiseLog("SPI Read 지연 적용: Rising Edge 감지 후 " + spiReadyDelayMs.ToString() + "ms 대기"); // 지연 적용 로그를 기록한다.
                    if (token.WaitHandle.WaitOne(spiReadyDelayMs))     // Thread.Sleep 대신 Capture Stop에 반응 가능한 방식으로 대기한다.
                    {
                        return;                                        // Capture Stop 요청이 있으면 Frame 수신을 중단한다.
                    }
                }
                // change(add)-hyungchul-20260504-1425 끝
                FrameSize size = frameSizeProvider != null ? frameSizeProvider() : new FrameSize(640, 480); // 현재 해상도를 얻는다.
                HimaxFrame frame = ReadFrameFromSpi(token);            // SPI로 Header와 Payload를 읽는다.
                EventHandler<HimaxFrameReceivedEventArgs> handler = FrameReceived; // Event handler를 지역 변수로 복사한다.
                if (handler != null)                                  // 등록된 handler가 있는지 검사한다.
                {
                    handler(this, new HimaxFrameReceivedEventArgs(frame, size)); // Frame 수신 Event를 발생시킨다.
                }
            }
            catch (OperationCanceledException)                         // 취소 예외를 처리한다.
            {
            }
            catch (Exception ex)                                       // 수신 중 오류를 처리한다.
            {
                RaiseLog("Frame 수신 실패: " + ex.Message);           // 오류 로그를 기록한다.
            }
            finally                                                    // 항상 Busy Flag를 해제한다.
            {
                Interlocked.Exchange(ref _captureBusy, 0);             // Busy Flag를 0으로 되돌린다.
            }
        }

        // 함수명: ReadFrameFromSpi
        // 목적 및 기능: SPI에서 17Byte Header를 읽고 Data Size만큼 Payload를 읽는다.
        // 입력 변수: token - 종료 토큰
        // 출력 변수: 없음
        // 리턴 값: HimaxFrame 객체
        // change(add)-hyungchul-20260503-2335
        private HimaxFrame ReadFrameFromSpi(CancellationToken token)
        {
            lock (_spiLock)                                           // SPI Transaction 보호를 위해 Lock을 잡는다.
            {
                try                                                    // Transaction 실패 시 Reset하기 위한 보호 구문이다.
                {
                    byte[] rawHeader = ReadExactSpiLocked(HimaxFrame.HeaderLength, false, token); // CS를 유지한 상태로 Header 17Byte를 읽는다.
                    HimaxHeader header = HimaxHeader.Parse(rawHeader); // Header를 파싱하고 검증한다.
                    byte[] payload;                                    // Payload 배열 변수를 준비한다.
                    if (header.JpegDataSize == 0)                     // Payload 크기가 0인지 검사한다.
                    {
                        payload = new byte[0];                         // 빈 Payload 배열을 생성한다.
                        Ft4222Native.FT4222_SPI_ResetTransaction(_spiHandle, 0); // CS 유지 상태를 정리하기 위해 Transaction을 Reset한다.
                    }
                    else                                               // Payload가 있는 경우다.
                    {
                        payload = ReadExactSpiLocked((int)header.JpegDataSize, true, token); // 마지막 Chunk에서 CS Transaction을 종료하며 Payload를 읽는다.
                    }
                    // change(add)-hyungchul-20260504-1425 시작: JPEG Decode 실패 원인 확인을 위해 Payload 앞/뒤 Byte를 로그로 기록한다.
                    if (header.Type == HimaxImageType.Jpeg)             // JPEG Frame인지 검사한다.
                    {
                        RaiseLog("JPEG Payload Debug: First16=" + BytesToHex(payload, 0, Math.Min(16, payload.Length)) + ", Last16=" + BytesToHex(payload, Math.Max(0, payload.Length - 16), Math.Min(16, payload.Length))); // JPEG Payload 앞/뒤 16Byte를 기록한다.
                    }
                    // change(add)-hyungchul-20260504-1425 끝
                    RaiseLog(string.Format("Header 수신 완료: Type={0}, Size={1} bytes", header.GetTypeDisplayText(), header.JpegDataSize)); // Header 수신 로그를 기록한다.
                    return new HimaxFrame(header, payload, DateTime.Now); // Frame 객체를 생성해 반환한다.
                }
                catch                                                  // Header 또는 Payload 읽기 실패를 처리한다.
                {
                    Ft4222Native.FT4222_SPI_ResetTransaction(_spiHandle, 0); // 실패한 SPI Transaction을 Reset한다.
                    throw;                                             // 원래 예외를 다시 던진다.
                }
            }
        }

        // 함수명: ReadExactSpiLocked
        // 목적 및 기능: 지정한 Byte 수를 SPI SingleRead로 Chunk 단위로 정확히 읽는다.
        // 입력 변수: byteCount - 읽을 Byte 수, endTransactionOnFinal - 마지막 Chunk에서 CS 종료 여부, token - 종료 토큰
        // 출력 변수: 없음
        // 리턴 값: 읽은 Byte 배열
        // change(add)-hyungchul-20260503-2335
        private byte[] ReadExactSpiLocked(int byteCount, bool endTransactionOnFinal, CancellationToken token)
        {
            if (byteCount < 0)                                        // Byte 수 유효성을 검사한다.
            {
                throw new ArgumentOutOfRangeException("byteCount");    // 음수 입력 예외를 발생시킨다.
            }
            byte[] result = new byte[byteCount];                       // 결과 버퍼를 생성한다.
            int offset = 0;                                            // 결과 버퍼 Offset을 초기화한다.
            int maxChunk = Math.Max(1, Math.Min((int)_maxTransferSize, 60000)); // Native 최대값과 안정 상한을 반영한 Chunk 크기다.

            while (offset < byteCount)                                // 요청 Byte를 모두 읽을 때까지 반복한다.
            {
                token.ThrowIfCancellationRequested();                  // 취소 요청을 검사한다.
                int chunk = Math.Min(maxChunk, byteCount - offset);    // 이번에 읽을 Chunk 크기를 계산한다.
                byte[] readBuffer = new byte[chunk];                   // Native Read용 Chunk 버퍼를 생성한다.
                UInt16 sizeOfRead = 0;                                 // 실제 읽은 크기 변수다.
                bool isEnd = (offset + chunk == byteCount) && endTransactionOnFinal; // 마지막 Chunk에서만 CS 종료 여부를 반영한다.
                FT4222_STATUS status = Ft4222Native.FT4222_SPIMaster_SingleRead(_spiHandle, readBuffer, (UInt16)chunk, out sizeOfRead, isEnd); // SPI Read를 수행한다.
                RequireOk(status, "SPI SingleRead");                  // SPI Read 결과를 검사한다.
                if (sizeOfRead != chunk)                               // 실제 읽은 크기와 요청 크기가 같은지 검사한다.
                {
                    throw new InvalidOperationException(string.Format("SPI Read 크기 불일치: 요청={0}, 수신={1}", chunk, sizeOfRead)); // 크기 불일치 예외를 발생시킨다.
                }
                Buffer.BlockCopy(readBuffer, 0, result, offset, chunk);// Chunk 데이터를 결과 버퍼로 복사한다.
                offset += chunk;                                       // Offset을 갱신한다.
            }
            return result;                                             // 완성된 결과 버퍼를 반환한다.
        }

        // 함수명: BytesToHex
        // 목적 및 기능: Debug 로그용으로 Byte 배열 일부를 Hex 문자열로 변환한다.
        // 입력 변수: data - 원본 Byte 배열, offset - 시작 위치, count - 변환할 Byte 수
        // 출력 변수: 없음
        // 리턴 값: 공백으로 구분된 Hex 문자열
        // change(add)-hyungchul-20260504-1425
        private static string BytesToHex(byte[] data, int offset, int count)
        {
            if (data == null || data.Length == 0 || count <= 0)          // 입력 데이터가 비어 있는지 검사한다.
            {
                return "";                                              // 빈 문자열을 반환한다.
            }
            if (offset < 0)                                             // Offset이 음수인지 검사한다.
            {
                offset = 0;                                             // 0으로 보정한다.
            }
            if (offset >= data.Length)                                  // Offset이 배열 범위를 넘었는지 검사한다.
            {
                return "";                                              // 빈 문자열을 반환한다.
            }
            int actualCount = Math.Min(count, data.Length - offset);     // 실제 변환할 길이를 계산한다.
            char[] chars = new char[(actualCount * 3) - 1];              // "XX XX" 형태의 문자 배열을 생성한다.
            const string hex = "0123456789ABCDEF";                      // Hex 변환 테이블을 정의한다.
            for (int i = 0; i < actualCount; i++)                       // 요청 Byte 수만큼 반복한다.
            {
                byte value = data[offset + i];                           // 현재 Byte를 읽는다.
                int charIndex = i * 3;                                   // 출력 문자 위치를 계산한다.
                chars[charIndex] = hex[value >> 4];                      // 상위 Nibble을 기록한다.
                chars[charIndex + 1] = hex[value & 0x0F];                // 하위 Nibble을 기록한다.
                if (i != actualCount - 1)                                // 마지막 Byte가 아닌지 검사한다.
                {
                    chars[charIndex + 2] = ' ';                          // Byte 사이 공백을 추가한다.
                }
            }
            return new string(chars);                                    // Hex 문자열을 반환한다.
        }

        // 함수명: ClearTriggerQueues
        // 목적 및 기능: 선택된 GPIO Trigger Queue와 현재 값을 읽어 이전 Event를 Clear한다.
        // 입력 변수: selectedPorts - 감시 GPIO 목록
        // 출력 변수: 없음
        // 리턴 값: 없음
        // change(add)-hyungchul-20260503-2335
        private void ClearTriggerQueues(IList<GPIO_Port> selectedPorts)
        {
            List<GPIO_Port> ports = NormalizePorts(selectedPorts);     // 중복 없는 GPIO 목록을 만든다.
            if (!ports.Contains(GPIO_Port.GPIO_PORT3))                 // GPIO3가 포함되어 있는지 검사한다.
            {
                ports.Add(GPIO_Port.GPIO_PORT3);                       // WAKE_INT 잔여 상태 Clear를 위해 GPIO3를 추가한다.
            }
            for (int index = 0; index < ports.Count; index++)          // GPIO 목록을 순회한다.
            {
                GPIO_Port port = ports[index];                         // 현재 Port를 얻는다.
                UInt16 queueSize = 0;                                  // Queue 크기 변수다.
                FT4222_STATUS status = Ft4222Native.FT4222_GPIO_GetTriggerStatus(_gpioHandle, port, out queueSize); // Queue 상태를 읽는다.
                if (status == FT4222_STATUS.FT4222_OK && queueSize > 0) // Queue가 있으면 읽는다.
                {
                    UInt16 readSize = (UInt16)Math.Min(queueSize, (UInt16)64); // 최대 64개만 읽는다.
                    GPIO_Trigger[] events = new GPIO_Trigger[readSize]; // Event 배열을 생성한다.
                    UInt16 sizeofRead = 0;                             // 실제 읽은 개수 변수다.
                    Ft4222Native.FT4222_GPIO_ReadTriggerQueue(_gpioHandle, port, events, readSize, out sizeofRead); // Queue를 읽어 Clear한다.
                }
                bool value;                                            // 현재 GPIO 값을 받을 변수다.
                Ft4222Native.FT4222_GPIO_Read(_gpioHandle, port, out value); // Read-Clear 특성을 이용해 잔여 상태를 정리한다.
            }
        }

        // 함수명: LogVersions
        // 목적 및 기능: D2XX 및 LibFT4222 버전과 Chip Mode를 로그에 기록한다.
        // 입력 변수: 없음
        // 출력 변수: 없음
        // 리턴 값: 없음
        // change(add)-hyungchul-20260503-2335
        private void LogVersions()
        {
            UInt32 d2xxDriver;                                        // D2XX Driver Version 변수다.
            UInt32 d2xxLibrary;                                       // D2XX Library Version 변수다.
            FT4222_Version ftVersion;                                 // FT4222 Version 구조체다.
            FT4222_STATUS status = Ft4222Native.GetLibVersion(_spiHandle, out d2xxDriver, out d2xxLibrary, out ftVersion); // 버전 정보를 읽는다.
            if (status == FT4222_STATUS.FT4222_OK)                    // 버전 읽기 결과를 검사한다.
            {
                RaiseLog("D2XX Driver  Ver: " + d2xxDriver.ToString("X8")); // Driver Version 로그를 기록한다.
                RaiseLog("D2XX Library Ver: " + d2xxLibrary.ToString("X8")); // Library Version 로그를 기록한다.
                RaiseLog("FT4222 DLL   Ver: " + ftVersion.dllVersion.ToString("X8")); // DLL Version 로그를 기록한다.
                RaiseLog("FT4222 Chip  Ver: " + ftVersion.chipVersion.ToString("X8")); // Chip Version 로그를 기록한다.
            }
            byte chipMode;                                             // Chip Mode 변수다.
            status = Ft4222Native.FT4222_GetChipMode(_spiHandle, out chipMode); // Chip Mode를 읽는다.
            if (status == FT4222_STATUS.FT4222_OK)                    // Chip Mode 읽기 결과를 검사한다.
            {
                RaiseLog("FT4222 Chip Mode: " + chipMode.ToString()); // Chip Mode 로그를 기록한다.
            }
        }

        // 함수명: CalculateSpiLocId
        // 목적 및 기능: Test Utility처럼 선택 LocID에서 SPI Interface LocID를 계산한다.
        // 입력 변수: selectedLocId - ComboBox 선택 LocID
        // 출력 변수: 없음
        // 리턴 값: SPI Interface LocID
        // change(add)-hyungchul-20260503-2335
        private static UInt32 CalculateSpiLocId(UInt32 selectedLocId)
        {
            if ((selectedLocId & 0xFF00) > 0)                         // 일반적인 FT4222 LocID 형식인지 검사한다.
            {
                return (selectedLocId & 0xFFF0) + 1;                  // Test Utility와 같이 Base+1을 SPI Interface로 사용한다.
            }
            return selectedLocId;                                      // 특수 LocID는 그대로 사용한다.
        }

        // 함수명: NormalizePorts
        // 목적 및 기능: GPIO 목록에서 중복을 제거하고 유효한 Port만 반환한다.
        // 입력 변수: selectedPorts - 원본 GPIO 목록
        // 출력 변수: 없음
        // 리턴 값: 정리된 GPIO 목록
        // change(add)-hyungchul-20260503-2335
        private static List<GPIO_Port> NormalizePorts(IList<GPIO_Port> selectedPorts)
        {
            List<GPIO_Port> ports = new List<GPIO_Port>();             // 결과 목록을 생성한다.
            if (selectedPorts == null)                                 // Null 목록인지 검사한다.
            {
                return ports;                                          // 빈 목록을 반환한다.
            }
            for (int index = 0; index < selectedPorts.Count; index++)  // 원본 목록을 순회한다.
            {
                GPIO_Port port = selectedPorts[index];                 // 현재 Port를 얻는다.
                if ((int)port >= 0 && (int)port <= 3 && !ports.Contains(port)) // 유효하고 중복이 아닌지 검사한다.
                {
                    ports.Add(port);                                   // 결과 목록에 추가한다.
                }
            }
            return ports;                                              // 정리된 목록을 반환한다.
        }

        // 함수명: BuildPortListText
        // 목적 및 기능: 선택 GPIO 목록을 사람이 읽기 좋은 문자열로 만든다.
        // 입력 변수: ports - GPIO 목록
        // 출력 변수: 없음
        // 리턴 값: GPIO 목록 문자열
        // change(add)-hyungchul-20260503-2335
        private static string BuildPortListText(IList<GPIO_Port> ports)
        {
            if (ports == null || ports.Count == 0)                    // 목록이 비어 있는지 검사한다.
            {
                return "None";                                        // None 문자열을 반환한다.
            }
            List<string> names = new List<string>();                   // 이름 목록을 생성한다.
            for (int index = 0; index < ports.Count; index++)          // GPIO 목록을 순회한다.
            {
                names.Add(GetPinName(ports[index]));                   // Pin 이름을 추가한다.
            }
            return string.Join(", ", names.ToArray());                // 쉼표로 연결한 문자열을 반환한다.
        }

        // 함수명: BuildGpioDirectionLog
        // 목적 및 기능: GPIO 방향 설정 로그 문자열을 만든다.
        // 입력 변수: dirs - GPIO 방향 배열
        // 출력 변수: 없음
        // 리턴 값: 방향 설정 문자열
        // change(add)-hyungchul-20260503-2335
        private static string BuildGpioDirectionLog(GPIO_Dir[] dirs)
        {
            return string.Format("GPIO 방향: Pin13={0}, Pin14={1}, Pin15={2}, Pin16={3}", dirs[0], dirs[1], dirs[2], dirs[3]); // 각 Pin 방향을 문자열로 반환한다.
        }

        // 함수명: GetPinName
        // 목적 및 기능: GPIO Port Enum을 Pin 이름 문자열로 변환한다.
        // 입력 변수: port - GPIO Port
        // 출력 변수: 없음
        // 리턴 값: Pin 이름 문자열
        // change(add)-hyungchul-20260503-2335
        private static string GetPinName(GPIO_Port port)
        {
            switch (port)                                              // Port 값에 따라 분기한다.
            {
                case GPIO_Port.GPIO_PORT0: return "Pin13 GPIO0";      // GPIO0 이름을 반환한다.
                case GPIO_Port.GPIO_PORT1: return "Pin14 GPIO1";      // GPIO1 이름을 반환한다.
                case GPIO_Port.GPIO_PORT2: return "Pin15 GPIO2";      // GPIO2 이름을 반환한다.
                case GPIO_Port.GPIO_PORT3: return "Pin16 GPIO3/WAKE_INT"; // GPIO3 이름을 반환한다.
                default: return "Unknown GPIO";                       // 알 수 없는 값의 이름을 반환한다.
            }
        }

        // 함수명: RequireOk
        // 목적 및 기능: FT4222_STATUS가 OK인지 검사하고 실패 시 예외를 발생시킨다.
        // 입력 변수: status - 검사할 상태, operationName - 작업 이름
        // 출력 변수: 없음
        // 리턴 값: 없음
        // change(add)-hyungchul-20260503-2335
        private static void RequireOk(FT4222_STATUS status, string operationName)
        {
            if (status != FT4222_STATUS.FT4222_OK)                    // 성공 상태인지 검사한다.
            {
                throw new InvalidOperationException(operationName + " 실패: " + status); // 실패 예외를 발생시킨다.
            }
        }

        // 함수명: RaiseLog
        // 목적 및 기능: LogGenerated Event를 안전하게 발생시킨다.
        // 입력 변수: text - 로그 문자열
        // 출력 변수: 없음
        // 리턴 값: 없음
        // change(add)-hyungchul-20260503-2335
        private void RaiseLog(string text)
        {
            EventHandler<string> handler = LogGenerated;               // Event handler를 지역 변수로 복사한다.
            if (handler != null)                                       // 등록된 handler가 있는지 검사한다.
            {
                handler(this, text);                                   // Log Event를 발생시킨다.
            }
        }

        // 함수명: ThrowIfDisposed
        // 목적 및 기능: Dispose 이후 객체 사용을 방지한다.
        // 입력 변수: 없음
        // 출력 변수: 없음
        // 리턴 값: 없음
        // change(add)-hyungchul-20260503-2335
        private void ThrowIfDisposed()
        {
            if (_disposed)                                             // Dispose 상태인지 검사한다.
            {
                throw new ObjectDisposedException("Ft4222Controller"); // Dispose 후 사용 예외를 발생시킨다.
            }
        }

        // 함수명: Dispose
        // 목적 및 기능: Controller 리소스를 해제한다.
        // 입력 변수: 없음
        // 출력 변수: 없음
        // 리턴 값: 없음
        // change(add)-hyungchul-20260503-2335
        public void Dispose()
        {
            if (_disposed)                                             // 이미 Dispose 되었는지 검사한다.
            {
                return;                                                // 중복 Dispose를 방지한다.
            }
            _disposed = true;                                          // Dispose 상태를 기록한다.
            Disconnect();                                              // Capture와 Native 핸들을 정리한다.
        }
    }
}
