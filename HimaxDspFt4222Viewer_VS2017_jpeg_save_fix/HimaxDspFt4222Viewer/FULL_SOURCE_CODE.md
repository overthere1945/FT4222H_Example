# HimaxDspFt4222Viewer 전체 소스 코드
생성일: 2026-05-05

## Program.cs
```csharp
// 파일명: Program.cs
// 목적: Himax DSP FT4222 SPI 이미지 수신 Viewer 애플리케이션의 진입점을 정의한다.
// 기능: Windows Forms 런타임을 초기화하고 MainForm을 실행한다.
// change(add)-hyungchul-20260503-2335

using System;
using System.Windows.Forms;

namespace HimaxDspFt4222Viewer
{
    internal static class Program
    {
        // 함수명: Main
        // 목적 및 기능: WinForms 애플리케이션을 시작하고 메인 화면을 표시한다.
        // 입력 변수: 없음
        // 출력 변수: 없음
        // 리턴 값: 없음
        // change(add)-hyungchul-20260503-2335
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();              // Windows 기본 비주얼 스타일을 활성화한다.
            Application.SetCompatibleTextRenderingDefault(false); // WinForms 기본 텍스트 렌더링 방식을 사용한다.
            Application.Run(new MainForm());               // 메인 폼을 생성하고 메시지 루프를 시작한다.
        }
    }
}
```

## Ft4222Native.cs
```csharp
// 파일명: Ft4222Native.cs
// 목적: FTDI D2XX DLL과 LibFT4222 DLL의 P/Invoke 선언을 한 곳에 모은다.
// 기능: 장치 열거, 장치 Open/Close, SPI Master Read, GPIO Interrupt Trigger, Event Notification API를 C#에서 호출할 수 있게 한다.
// 주의: 본 프로젝트는 Visual Studio 2017 + .NET Framework 4.6.1 + x64 빌드를 기본으로 한다.
// change(add)-hyungchul-20260503-2335

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace HimaxDspFt4222Viewer
{
    internal static class Ft4222Native
    {
        private const string Ftd2xxDllName = "ftd2xx.dll";             // D2XX 드라이버 DLL 이름이다.
        private const string LibFt4222DllName = "LibFT4222-64.dll";    // x64 LibFT4222 DLL 이름이다.

        public const byte FtOpenByLocation = 4;                        // FT_OpenEx에서 LocID로 여는 옵션 값이다.
        public const uint FtEventRxChar = 1;                           // D2XX FT_EVENT_RXCHAR 이벤트 마스크 값이다.
        public const uint Ft4222VidPid = 0x0403601C;                   // FT4222H VID/PID 조합 값이다.

        // 함수명: FT_CreateDeviceInfoList
        // 목적 및 기능: FTDI 장치 목록을 생성하고 장치 개수를 얻는다.
        // 입력 변수: numdevs - 장치 개수를 받을 참조 변수
        // 출력 변수: numdevs - 감지된 장치 개수
        // 리턴 값: FT_STATUS
        // change(add)-hyungchul-20260503-2335
        [DllImport(Ftd2xxDllName)]
        private static extern FT_STATUS FT_CreateDeviceInfoList(ref UInt32 numdevs);

        // 함수명: FT_GetDeviceInfoDetail
        // 목적 및 기능: 지정 인덱스의 FTDI 장치 상세 정보를 얻는다.
        // 입력 변수: index - 장치 인덱스
        // 출력 변수: flags/type/id/locid/serialnumber/description/ftHandle - 장치 정보
        // 리턴 값: FT_STATUS
        // change(add)-hyungchul-20260503-2335
        [DllImport(Ftd2xxDllName)]
        private static extern FT_STATUS FT_GetDeviceInfoDetail(UInt32 index, ref UInt32 flags, ref FT_DEVICE chiptype, ref UInt32 id, ref UInt32 locid, byte[] serialnumber, byte[] description, ref IntPtr ftHandle);

        // 함수명: FT_OpenEx
        // 목적 및 기능: FTDI 장치를 지정 조건으로 연다.
        // 입력 변수: pvArg1 - LocID, dwFlags - Open 옵션
        // 출력 변수: ftHandle - 열린 장치 핸들
        // 리턴 값: FT_STATUS
        // change(add)-hyungchul-20260503-2335
        [DllImport(Ftd2xxDllName)]
        private static extern FT_STATUS FT_OpenEx(UInt32 pvArg1, UInt32 dwFlags, ref IntPtr ftHandle);

        // 함수명: FT_Close
        // 목적 및 기능: FTDI 장치 핸들을 닫는다.
        // 입력 변수: ftHandle - 닫을 장치 핸들
        // 출력 변수: 없음
        // 리턴 값: FT_STATUS
        // change(add)-hyungchul-20260503-2335
        [DllImport(Ftd2xxDllName)]
        private static extern FT_STATUS FT_Close(IntPtr ftHandle);

        // 함수명: FT_GetLibraryVersion
        // 목적 및 기능: D2XX 라이브러리 버전을 얻는다.
        // 입력 변수: lpdwLibraryVersion - 버전을 받을 참조 변수
        // 출력 변수: lpdwLibraryVersion - D2XX 라이브러리 버전
        // 리턴 값: FT_STATUS
        // change(add)-hyungchul-20260503-2335
        [DllImport(Ftd2xxDllName)]
        private static extern FT_STATUS FT_GetLibraryVersion(ref UInt32 lpdwLibraryVersion);

        // 함수명: FT_GetDriverVersion
        // 목적 및 기능: D2XX 드라이버 버전을 얻는다.
        // 입력 변수: ftHandle - 열린 장치 핸들, lpdwDriverVersion - 버전을 받을 참조 변수
        // 출력 변수: lpdwDriverVersion - D2XX 드라이버 버전
        // 리턴 값: FT_STATUS
        // change(add)-hyungchul-20260503-2335
        [DllImport(Ftd2xxDllName)]
        private static extern FT_STATUS FT_GetDriverVersion(IntPtr ftHandle, ref UInt32 lpdwDriverVersion);

        // 함수명: FT_SetEventNotification
        // 목적 및 기능: D2XX 이벤트 통지 핸들을 등록한다.
        // 입력 변수: ftHandle - 열린 장치 핸들, dwEventMask - 이벤트 마스크, pvArgs - Win32 Event Handle
        // 출력 변수: 없음
        // 리턴 값: FT_STATUS
        // change(add)-hyungchul-20260503-2335
        [DllImport(Ftd2xxDllName)]
        internal static extern FT_STATUS FT_SetEventNotification(IntPtr ftHandle, UInt32 dwEventMask, IntPtr pvArgs);

        // 함수명: FT_GetStatus
        // 목적 및 기능: D2XX 수신/송신 큐 상태와 이벤트 상태를 얻는다.
        // 입력 변수: ftHandle - 열린 장치 핸들
        // 출력 변수: rxBytes/txBytes/eventDWord - 큐 및 이벤트 상태
        // 리턴 값: FT_STATUS
        // change(add)-hyungchul-20260503-2335
        [DllImport(Ftd2xxDllName)]
        internal static extern FT_STATUS FT_GetStatus(IntPtr ftHandle, ref UInt32 rxBytes, ref UInt32 txBytes, ref UInt32 eventDWord);

        // 함수명: FT4222_UnInitialize
        // 목적 및 기능: LibFT4222로 초기화한 기능을 해제한다.
        // 입력 변수: ftHandle - 열린 장치 핸들
        // 출력 변수: 없음
        // 리턴 값: FT4222_STATUS
        // change(add)-hyungchul-20260503-2335
        [DllImport(LibFt4222DllName, CallingConvention = CallingConvention.StdCall)]
        internal static extern FT4222_STATUS FT4222_UnInitialize(IntPtr ftHandle);

        // 함수명: FT4222_SetClock
        // 목적 및 기능: FT4222 시스템 클럭을 설정한다.
        // 입력 변수: ftHandle - 열린 장치 핸들, clk - 시스템 클럭
        // 출력 변수: 없음
        // 리턴 값: FT4222_STATUS
        // change(add)-hyungchul-20260503-2335
        [DllImport(LibFt4222DllName, CallingConvention = CallingConvention.StdCall)]
        internal static extern FT4222_STATUS FT4222_SetClock(IntPtr ftHandle, FT4222_ClockRate clk);

        // 함수명: FT4222_GetClock
        // 목적 및 기능: FT4222 시스템 클럭을 읽는다.
        // 입력 변수: ftHandle - 열린 장치 핸들
        // 출력 변수: clk - 현재 시스템 클럭
        // 리턴 값: FT4222_STATUS
        // change(add)-hyungchul-20260503-2335
        [DllImport(LibFt4222DllName, CallingConvention = CallingConvention.StdCall)]
        internal static extern FT4222_STATUS FT4222_GetClock(IntPtr ftHandle, out FT4222_ClockRate clk);

        // 함수명: FT4222_SetWakeUpInterrupt
        // 목적 및 기능: WAKE_INT Interrupt 기능을 켜거나 끈다.
        // 입력 변수: ftHandle - GPIO 인터페이스 핸들, enable - 활성화 여부
        // 출력 변수: 없음
        // 리턴 값: FT4222_STATUS
        // change(add)-hyungchul-20260503-2335
        [DllImport(LibFt4222DllName, CallingConvention = CallingConvention.StdCall)]
        internal static extern FT4222_STATUS FT4222_SetWakeUpInterrupt(IntPtr ftHandle, bool enable);

        // 함수명: FT4222_SetSuspendOut
        // 목적 및 기능: GPIO2/SUSPOUT 핀을 일반 GPIO로 사용할 수 있도록 SuspendOut 기능을 켜거나 끈다.
        // 입력 변수: ftHandle - GPIO 인터페이스 핸들, enable - SuspendOut 활성화 여부
        // 출력 변수: 없음
        // 리턴 값: FT4222_STATUS
        // change(add)-hyungchul-20260504-1305
        [DllImport(LibFt4222DllName, CallingConvention = CallingConvention.StdCall)]
        internal static extern FT4222_STATUS FT4222_SetSuspendOut(IntPtr ftHandle, bool enable);

        // 함수명: FT4222_SetInterruptTrigger
        // 목적 및 기능: WAKE_INT Interrupt Trigger 조건을 설정한다.
        // 입력 변수: ftHandle - GPIO 인터페이스 핸들, trigger - Trigger 조건
        // 출력 변수: 없음
        // 리턴 값: FT4222_STATUS
        // change(add)-hyungchul-20260503-2335
        [DllImport(LibFt4222DllName, CallingConvention = CallingConvention.StdCall)]
        internal static extern FT4222_STATUS FT4222_SetInterruptTrigger(IntPtr ftHandle, GPIO_Trigger trigger);

        // 함수명: FT4222_GetMaxTransferSize
        // 목적 및 기능: FT4222 SPI 최대 전송 크기를 얻는다.
        // 입력 변수: ftHandle - 열린 장치 핸들
        // 출력 변수: pMaxSize - 최대 전송 크기
        // 리턴 값: FT4222_STATUS
        // change(add)-hyungchul-20260503-2335
        [DllImport(LibFt4222DllName, CallingConvention = CallingConvention.StdCall)]
        internal static extern FT4222_STATUS FT4222_GetMaxTransferSize(IntPtr ftHandle, out UInt16 pMaxSize);

        // 함수명: FT4222_GetVersion
        // 목적 및 기능: FT4222 DLL 및 Chip 버전을 얻는다.
        // 입력 변수: ftHandle - 열린 장치 핸들
        // 출력 변수: pVersion - 버전 정보
        // 리턴 값: FT4222_STATUS
        // change(add)-hyungchul-20260503-2335
        [DllImport(LibFt4222DllName, CallingConvention = CallingConvention.StdCall)]
        internal static extern FT4222_STATUS FT4222_GetVersion(IntPtr ftHandle, out FT4222_Version pVersion);

        // 함수명: FT4222_GetChipMode
        // 목적 및 기능: FT4222 Chip Mode를 얻는다.
        // 입력 변수: ftHandle - 열린 장치 핸들
        // 출력 변수: pChipMode - Chip Mode 값
        // 리턴 값: FT4222_STATUS
        // change(add)-hyungchul-20260503-2335
        [DllImport(LibFt4222DllName, CallingConvention = CallingConvention.StdCall)]
        internal static extern FT4222_STATUS FT4222_GetChipMode(IntPtr ftHandle, out byte pChipMode);

        // 함수명: FT4222_SPIMaster_Init
        // 목적 및 기능: FT4222를 SPI Master로 초기화한다.
        // 입력 변수: ftHandle/ioLine/clock/cpol/cpha/ssoMap - SPI 설정 값
        // 출력 변수: 없음
        // 리턴 값: FT4222_STATUS
        // change(add)-hyungchul-20260503-2335
        [DllImport(LibFt4222DllName, CallingConvention = CallingConvention.StdCall)]
        internal static extern FT4222_STATUS FT4222_SPIMaster_Init(IntPtr ftHandle, FT4222_SPIMode ioLine, FT4222_SPIClock clock, FT4222_SPICPOL cpol, FT4222_SPICPHA cpha, byte ssoMap);

        // 함수명: FT4222_SPIMaster_SetCS
        // 목적 및 기능: SPI Chip Select Active Level을 설정한다.
        // 입력 변수: ftHandle - SPI 핸들, cs - CS Active Level
        // 출력 변수: 없음
        // 리턴 값: FT4222_STATUS
        // change(add)-hyungchul-20260503-2335
        [DllImport(LibFt4222DllName, CallingConvention = CallingConvention.StdCall)]
        internal static extern FT4222_STATUS FT4222_SPIMaster_SetCS(IntPtr ftHandle, SPI_ChipSelect cs);

        // 함수명: FT4222_SPIMaster_SingleRead
        // 목적 및 기능: SPI Master Single Line Read를 수행한다.
        // 입력 변수: ftHandle - SPI 핸들, bufferSize - 읽을 크기, isEndTransaction - CS Transaction 종료 여부
        // 출력 변수: buffer - 읽은 데이터, sizeOfRead - 실제 읽은 크기
        // 리턴 값: FT4222_STATUS
        // change(add)-hyungchul-20260503-2335
        [DllImport(LibFt4222DllName, CallingConvention = CallingConvention.StdCall)]
        internal static extern FT4222_STATUS FT4222_SPIMaster_SingleRead(IntPtr ftHandle, [In, Out] byte[] buffer, UInt16 bufferSize, out UInt16 sizeOfRead, bool isEndTransaction);

        // 함수명: FT4222_SPIMaster_SingleReadWrite
        // 목적 및 기능: SPI Master Single Line Read/Write를 동시에 수행한다.
        // 입력 변수: ftHandle/writeBuffer/bufferSize/isEndTransaction - 송신 데이터와 전송 설정
        // 출력 변수: readBuffer/sizeTransferred - 수신 데이터와 전송 크기
        // 리턴 값: FT4222_STATUS
        // change(add)-hyungchul-20260503-2335
        [DllImport(LibFt4222DllName, CallingConvention = CallingConvention.StdCall)]
        internal static extern FT4222_STATUS FT4222_SPIMaster_SingleReadWrite(IntPtr ftHandle, [In, Out] byte[] readBuffer, byte[] writeBuffer, UInt16 bufferSize, out UInt16 sizeTransferred, bool isEndTransaction);

        // 함수명: FT4222_SPI_SetDrivingStrength
        // 목적 및 기능: SPI CLK/IO/SSO Driving Strength를 설정한다.
        // 입력 변수: ftHandle/clkStrength/ioStrength/ssoStrength - Drive 강도
        // 출력 변수: 없음
        // 리턴 값: FT4222_STATUS
        // change(add)-hyungchul-20260503-2335
        [DllImport(LibFt4222DllName, CallingConvention = CallingConvention.StdCall)]
        internal static extern FT4222_STATUS FT4222_SPI_SetDrivingStrength(IntPtr ftHandle, SPI_DrivingStrength clkStrength, SPI_DrivingStrength ioStrength, SPI_DrivingStrength ssoStrength);

        // 함수명: FT4222_SPI_ResetTransaction
        // 목적 및 기능: 지정 SPI Transaction 상태를 Reset한다.
        // 입력 변수: ftHandle - SPI 핸들, spiIdx - SPI 인덱스
        // 출력 변수: 없음
        // 리턴 값: FT4222_STATUS
        // change(add)-hyungchul-20260503-2335
        [DllImport(LibFt4222DllName, CallingConvention = CallingConvention.StdCall)]
        internal static extern FT4222_STATUS FT4222_SPI_ResetTransaction(IntPtr ftHandle, byte spiIdx);

        // 함수명: FT4222_SPI_Reset
        // 목적 및 기능: SPI 기능을 Reset한다.
        // 입력 변수: ftHandle - SPI 핸들
        // 출력 변수: 없음
        // 리턴 값: FT4222_STATUS
        // change(add)-hyungchul-20260503-2335
        [DllImport(LibFt4222DllName, CallingConvention = CallingConvention.StdCall)]
        internal static extern FT4222_STATUS FT4222_SPI_Reset(IntPtr ftHandle);

        // 함수명: FT4222_GPIO_Init
        // 목적 및 기능: FT4222 GPIO 방향을 초기화한다.
        // 입력 변수: ftHandle - GPIO 핸들, gpioDir - GPIO0~3 방향 배열
        // 출력 변수: 없음
        // 리턴 값: FT4222_STATUS
        // change(add)-hyungchul-20260503-2335
        [DllImport(LibFt4222DllName, CallingConvention = CallingConvention.StdCall)]
        internal static extern FT4222_STATUS FT4222_GPIO_Init(IntPtr ftHandle, GPIO_Dir[] gpioDir);

        // 함수명: FT4222_GPIO_Read
        // 목적 및 기능: 지정 GPIO Pin 값을 읽는다.
        // 입력 변수: ftHandle - GPIO 핸들, portNum - GPIO Port
        // 출력 변수: value - 읽은 Pin 값
        // 리턴 값: FT4222_STATUS
        // change(add)-hyungchul-20260503-2335
        [DllImport(LibFt4222DllName, CallingConvention = CallingConvention.StdCall)]
        internal static extern FT4222_STATUS FT4222_GPIO_Read(IntPtr ftHandle, GPIO_Port portNum, out bool value);

        // 함수명: FT4222_GPIO_Write
        // 목적 및 기능: 지정 GPIO Pin 값을 쓴다.
        // 입력 변수: ftHandle - GPIO 핸들, portNum - GPIO Port, bValue - 출력 값
        // 출력 변수: 없음
        // 리턴 값: FT4222_STATUS
        // change(add)-hyungchul-20260503-2335
        [DllImport(LibFt4222DllName, CallingConvention = CallingConvention.StdCall)]
        internal static extern FT4222_STATUS FT4222_GPIO_Write(IntPtr ftHandle, GPIO_Port portNum, bool bValue);

        // 함수명: FT4222_GPIO_SetInputTrigger
        // 목적 및 기능: 지정 GPIO 입력 Pin의 Trigger 조건을 설정한다.
        // 입력 변수: ftHandle - GPIO 핸들, portNum - GPIO Port, trigger - Trigger 조건
        // 출력 변수: 없음
        // 리턴 값: FT4222_STATUS
        // change(add)-hyungchul-20260503-2335
        [DllImport(LibFt4222DllName, CallingConvention = CallingConvention.StdCall)]
        internal static extern FT4222_STATUS FT4222_GPIO_SetInputTrigger(IntPtr ftHandle, GPIO_Port portNum, GPIO_Trigger trigger);

        // 함수명: FT4222_GPIO_GetTriggerStatus
        // 목적 및 기능: GPIO Trigger Queue에 쌓인 Event 개수를 얻는다.
        // 입력 변수: ftHandle - GPIO 핸들, portNum - GPIO Port
        // 출력 변수: queueSize - Event 개수
        // 리턴 값: FT4222_STATUS
        // change(add)-hyungchul-20260503-2335
        [DllImport(LibFt4222DllName, CallingConvention = CallingConvention.StdCall)]
        internal static extern FT4222_STATUS FT4222_GPIO_GetTriggerStatus(IntPtr ftHandle, GPIO_Port portNum, out UInt16 queueSize);

        // 함수명: FT4222_GPIO_ReadTriggerQueue
        // 목적 및 기능: GPIO Trigger Queue 내용을 읽고 Clear한다.
        // 입력 변수: ftHandle - GPIO 핸들, portNum - GPIO Port, readSize - 읽을 Event 개수
        // 출력 변수: events - 읽은 Event 배열, sizeofRead - 실제 읽은 Event 개수
        // 리턴 값: FT4222_STATUS
        // change(add)-hyungchul-20260503-2335
        [DllImport(LibFt4222DllName, CallingConvention = CallingConvention.StdCall)]
        internal static extern FT4222_STATUS FT4222_GPIO_ReadTriggerQueue(IntPtr ftHandle, GPIO_Port portNum, [In, Out] GPIO_Trigger[] events, UInt16 readSize, out UInt16 sizeofRead);

        // 함수명: EnumerateDevices
        // 목적 및 기능: PC에 연결된 FTDI 장치 목록을 C# 객체 목록으로 반환한다.
        // 입력 변수: 없음
        // 출력 변수: 없음
        // 리턴 값: FtDeviceInfo 목록
        // change(add)-hyungchul-20260503-2335
        internal static List<FtDeviceInfo> EnumerateDevices()
        {
            List<FtDeviceInfo> devices = new List<FtDeviceInfo>();     // 반환할 장치 목록을 생성한다.
            UInt32 count = 0;                                          // 장치 개수를 받을 변수를 준비한다.
            FT_STATUS status = FT_CreateDeviceInfoList(ref count);     // D2XX 장치 목록을 생성한다.
            if (status != FT_STATUS.FT_OK)                             // API 호출 결과를 검사한다.
            {
                throw new InvalidOperationException("FT_CreateDeviceInfoList 실패: " + status); // 실패 시 예외를 던진다.
            }

            for (UInt32 index = 0; index < count; index++)             // 감지된 장치 개수만큼 반복한다.
            {
                UInt32 flags = 0;                                      // 장치 상태 Flag를 받을 변수다.
                FT_DEVICE type = FT_DEVICE.FT_DEVICE_UNKNOWN;          // 장치 Type을 받을 변수다.
                UInt32 id = 0;                                         // VID/PID를 받을 변수다.
                UInt32 locid = 0;                                      // LocID를 받을 변수다.
                IntPtr handle = IntPtr.Zero;                           // 장치 핸들 정보용 변수다.
                byte[] serialBytes = new byte[16];                     // Serial Number 버퍼다.
                byte[] descBytes = new byte[64];                       // Description 버퍼다.

                status = FT_GetDeviceInfoDetail(index, ref flags, ref type, ref id, ref locid, serialBytes, descBytes, ref handle); // 상세 정보를 읽는다.
                if (status != FT_STATUS.FT_OK)                         // 상세 정보 읽기 결과를 검사한다.
                {
                    continue;                                          // 일부 장치 정보가 실패해도 나머지 장치를 계속 검사한다.
                }

                FtDeviceInfo info = new FtDeviceInfo();                // C# 장치 정보 객체를 생성한다.
                info.Index = index;                                    // D2XX 장치 인덱스를 저장한다.
                info.Flags = flags;                                    // 장치 Flag를 저장한다.
                info.Type = type;                                      // 장치 Type을 저장한다.
                info.ID = id;                                          // VID/PID를 저장한다.
                info.LocId = locid;                                    // LocID를 저장한다.
                info.SerialNumber = DecodeNullTerminatedAscii(serialBytes); // Serial Number를 문자열로 변환한다.
                info.Description = DecodeNullTerminatedAscii(descBytes);     // Description을 문자열로 변환한다.
                info.FtHandle = handle;                                // 정보용 핸들 값을 저장한다.

                if (!string.IsNullOrEmpty(info.Description) && info.LocId != 0) // 유효한 설명과 LocID가 있는 장치만 추가한다.
                {
                    devices.Add(info);                                 // 목록에 장치를 추가한다.
                }
            }

            devices.Sort(delegate (FtDeviceInfo left, FtDeviceInfo right) // UI 표시가 일정하도록 LocID 기준 정렬한다.
            {
                return left.LocId.CompareTo(right.LocId);              // LocID 오름차순 비교 결과를 반환한다.
            });
            return devices;                                            // 완성된 장치 목록을 반환한다.
        }

        // 함수명: OpenByLocation
        // 목적 및 기능: LocID로 FTDI 장치를 열고 FT4222_STATUS 형태로 반환한다.
        // 입력 변수: location - 열 장치 LocID
        // 출력 변수: ftHandle - 열린 장치 핸들
        // 리턴 값: FT4222_STATUS
        // change(add)-hyungchul-20260503-2335
        internal static FT4222_STATUS OpenByLocation(UInt32 location, out IntPtr ftHandle)
        {
            ftHandle = IntPtr.Zero;                                    // 실패 시 안전하도록 핸들을 Zero로 초기화한다.
            FT_STATUS status = FT_OpenEx(location, FtOpenByLocation, ref ftHandle); // LocID로 장치를 연다.
            if (status != FT_STATUS.FT_OK)                             // D2XX 상태를 검사한다.
            {
                ftHandle = IntPtr.Zero;                                // 실패 시 핸들을 Zero로 되돌린다.
                return FT4222_STATUS.FT4222_DEVICE_NOT_FOUND;          // FT4222 형태의 실패 상태를 반환한다.
            }
            return FT4222_STATUS.FT4222_OK;                            // 성공 상태를 반환한다.
        }

        // 함수명: CloseHandle
        // 목적 및 기능: FTDI 핸들을 안전하게 닫는다.
        // 입력 변수: ftHandle - 닫을 핸들
        // 출력 변수: 없음
        // 리턴 값: 없음
        // change(add)-hyungchul-20260503-2335
        internal static void CloseHandle(IntPtr ftHandle)
        {
            if (ftHandle == IntPtr.Zero)                               // 핸들이 열려 있지 않으면 종료한다.
            {
                return;                                                // 중복 Close를 방지한다.
            }

            try                                                        // Native Close 중 예외를 막기 위한 보호 구문이다.
            {
                FT_Close(ftHandle);                                    // D2XX 핸들을 닫는다.
            }
            catch                                                      // 종료 경로에서 예외가 전파되지 않도록 한다.
            {
            }
        }

        // 함수명: GetLibVersion
        // 목적 및 기능: D2XX Driver/Library와 FT4222 DLL/Chip 버전을 읽는다.
        // 입력 변수: ftHandle - 열린 장치 핸들
        // 출력 변수: d2xxDriverVersion/d2xxLibraryVersion/ft4222Version - 버전 정보
        // 리턴 값: FT4222_STATUS
        // change(add)-hyungchul-20260503-2335
        internal static FT4222_STATUS GetLibVersion(IntPtr ftHandle, out UInt32 d2xxDriverVersion, out UInt32 d2xxLibraryVersion, out FT4222_Version ft4222Version)
        {
            d2xxDriverVersion = 0;                                     // Driver Version 기본 값을 설정한다.
            d2xxLibraryVersion = 0;                                    // Library Version 기본 값을 설정한다.
            ft4222Version = new FT4222_Version();                      // FT4222 Version 구조체를 초기화한다.
            FT_STATUS ftStatus = FT_GetDriverVersion(ftHandle, ref d2xxDriverVersion); // Driver Version을 읽는다.
            if (ftStatus != FT_STATUS.FT_OK)                           // Driver Version 결과를 검사한다.
            {
                return FT4222_STATUS.FT4222_OTHER_ERROR;               // 실패 상태를 반환한다.
            }
            ftStatus = FT_GetLibraryVersion(ref d2xxLibraryVersion);   // D2XX Library Version을 읽는다.
            if (ftStatus != FT_STATUS.FT_OK)                           // Library Version 결과를 검사한다.
            {
                return FT4222_STATUS.FT4222_OTHER_ERROR;               // 실패 상태를 반환한다.
            }
            return FT4222_GetVersion(ftHandle, out ft4222Version);     // FT4222 DLL/Chip Version을 읽고 결과를 반환한다.
        }

        // 함수명: DecodeNullTerminatedAscii
        // 목적 및 기능: Native에서 받은 NULL 종료 ASCII 버퍼를 C# 문자열로 변환한다.
        // 입력 변수: data - NULL 종료 ASCII 바이트 배열
        // 출력 변수: 없음
        // 리턴 값: 변환된 문자열
        // change(add)-hyungchul-20260503-2335
        private static string DecodeNullTerminatedAscii(byte[] data)
        {
            int length = Array.IndexOf<byte>(data, 0);                 // NULL 종료 위치를 찾는다.
            if (length < 0)                                            // NULL이 없으면 전체 버퍼 길이를 사용한다.
            {
                length = data.Length;                                  // 전체 길이를 문자열 길이로 사용한다.
            }
            return Encoding.ASCII.GetString(data, 0, length).Trim();   // ASCII 문자열로 변환하고 공백을 제거한다.
        }
    }

    internal sealed class FtDeviceInfo
    {
        public UInt32 Index;                                           // D2XX 장치 인덱스다.
        public UInt32 Flags;                                           // D2XX 장치 상태 Flag다.
        public FT_DEVICE Type;                                         // FTDI 장치 Type이다.
        public UInt32 ID;                                              // VID/PID 값이다.
        public UInt32 LocId;                                           // 물리 Location ID다.
        public string SerialNumber;                                    // Serial Number 문자열이다.
        public string Description;                                     // 장치 Description 문자열이다.
        public IntPtr FtHandle;                                        // 정보용 Native 핸들 값이다.

        // 함수명: ToString
        // 목적 및 기능: ComboBox에 표시할 장치 문자열을 생성한다.
        // 입력 변수: 없음
        // 출력 변수: 없음
        // 리턴 값: 장치 표시 문자열
        // change(add)-hyungchul-20260503-2335
        public override string ToString()
        {
            return string.Format("[{0}] {1}, VID_PID:{2:X8}, LocID:{3:X4}, SN:{4}", Index, Description, ID, LocId, SerialNumber); // Test Utility와 유사한 표시 문자열을 반환한다.
        }
    }

    internal enum FT_STATUS
    {
        FT_OK = 0,                                                     // 정상 상태다.
        FT_INVALID_HANDLE = 1,                                         // 잘못된 핸들 상태다.
        FT_DEVICE_NOT_FOUND = 2,                                       // 장치 미발견 상태다.
        FT_DEVICE_NOT_OPENED = 3,                                      // 장치 미Open 상태다.
        FT_IO_ERROR = 4,                                               // I/O 오류 상태다.
        FT_INSUFFICIENT_RESOURCES = 5,                                 // 리소스 부족 상태다.
        FT_INVALID_PARAMETER = 6,                                      // 잘못된 파라미터 상태다.
        FT_INVALID_BAUD_RATE = 7,                                      // 잘못된 Baud Rate 상태다.
        FT_DEVICE_NOT_OPENED_FOR_ERASE = 8,                            // Erase용으로 열리지 않은 상태다.
        FT_DEVICE_NOT_OPENED_FOR_WRITE = 9,                            // Write용으로 열리지 않은 상태다.
        FT_FAILED_TO_WRITE_DEVICE = 10,                                // 장치 Write 실패 상태다.
        FT_EEPROM_READ_FAILED = 11,                                    // EEPROM Read 실패 상태다.
        FT_EEPROM_WRITE_FAILED = 12,                                   // EEPROM Write 실패 상태다.
        FT_EEPROM_ERASE_FAILED = 13,                                   // EEPROM Erase 실패 상태다.
        FT_EEPROM_NOT_PRESENT = 14,                                    // EEPROM 없음 상태다.
        FT_EEPROM_NOT_PROGRAMMED = 15,                                 // EEPROM 미Program 상태다.
        FT_INVALID_ARGS = 16,                                          // 잘못된 인자 상태다.
        FT_NOT_SUPPORTED = 17,                                         // 미지원 상태다.
        FT_OTHER_ERROR = 18,                                           // 기타 오류 상태다.
        FT_DEVICE_LIST_NOT_READY = 19                                  // 장치 목록 미준비 상태다.
    }

    internal enum FT_DEVICE
    {
        FT_DEVICE_BM = 0,                                              // FTDI BM 계열이다.
        FT_DEVICE_AM = 1,                                              // FTDI AM 계열이다.
        FT_DEVICE_100AX = 2,                                           // FTDI 100AX 계열이다.
        FT_DEVICE_UNKNOWN = 3,                                         // 알 수 없는 장치다.
        FT_DEVICE_2232C = 4,                                           // FT2232C 장치다.
        FT_DEVICE_232R = 5,                                            // FT232R 장치다.
        FT_DEVICE_2232H = 6,                                           // FT2232H 장치다.
        FT_DEVICE_4232H = 7,                                           // FT4232H 장치다.
        FT_DEVICE_232H = 8,                                            // FT232H 장치다.
        FT_DEVICE_X_SERIES = 9,                                        // X-Series 장치다.
        FT_DEVICE_4222H_0 = 10,                                        // FT4222H Mode 0 장치다.
        FT_DEVICE_4222H_1_2 = 11,                                      // FT4222H Mode 1/2 장치다.
        FT_DEVICE_4222H_3 = 12,                                        // FT4222H Mode 3 장치다.
        FT_DEVICE_4222_PROG = 13                                       // FT4222 Programming 장치다.
    }

    internal enum FT4222_STATUS
    {
        FT4222_OK = 0,                                                 // 정상 상태다.
        FT4222_INVALID_HANDLE = 1,                                     // 잘못된 핸들 상태다.
        FT4222_DEVICE_NOT_FOUND = 2,                                   // 장치 미발견 상태다.
        FT4222_DEVICE_NOT_OPENED = 3,                                  // 장치 미Open 상태다.
        FT4222_IO_ERROR = 4,                                           // I/O 오류 상태다.
        FT4222_INSUFFICIENT_RESOURCES = 5,                             // 리소스 부족 상태다.
        FT4222_INVALID_PARAMETER = 6,                                  // 잘못된 파라미터 상태다.
        FT4222_INVALID_BAUD_RATE = 7,                                  // 잘못된 Baud Rate 상태다.
        FT4222_DEVICE_NOT_OPENED_FOR_ERASE = 8,                        // Erase용 미Open 상태다.
        FT4222_DEVICE_NOT_OPENED_FOR_WRITE = 9,                        // Write용 미Open 상태다.
        FT4222_FAILED_TO_WRITE_DEVICE = 10,                            // 장치 Write 실패 상태다.
        FT4222_EEPROM_READ_FAILED = 11,                                // EEPROM Read 실패 상태다.
        FT4222_EEPROM_WRITE_FAILED = 12,                               // EEPROM Write 실패 상태다.
        FT4222_EEPROM_ERASE_FAILED = 13,                               // EEPROM Erase 실패 상태다.
        FT4222_EEPROM_NOT_PRESENT = 14,                                // EEPROM 없음 상태다.
        FT4222_EEPROM_NOT_PROGRAMMED = 15,                             // EEPROM 미Program 상태다.
        FT4222_INVALID_ARGS = 16,                                      // 잘못된 인자 상태다.
        FT4222_NOT_SUPPORTED = 17,                                     // 미지원 상태다.
        FT4222_OTHER_ERROR = 18,                                       // 기타 오류 상태다.
        FT4222_DEVICE_LIST_NOT_READY = 19,                             // 장치 목록 미준비 상태다.
        FT4222_DEVICE_NOT_SUPPORTED = 1000,                            // 지원하지 않는 장치 상태다.
        FT4222_CLK_NOT_SUPPORTED = 1001,                               // 지원하지 않는 Clock 상태다.
        FT4222_VENDER_CMD_NOT_SUPPORTED = 1002,                        // Vendor Command 미지원 상태다.
        FT4222_IS_NOT_SPI_MODE = 1003,                                 // SPI Mode가 아닌 상태다.
        FT4222_IS_NOT_I2C_MODE = 1004,                                 // I2C Mode가 아닌 상태다.
        FT4222_IS_NOT_SPI_SINGLE_MODE = 1005,                          // SPI Single Mode가 아닌 상태다.
        FT4222_IS_NOT_SPI_MULTI_MODE = 1006,                           // SPI Multi Mode가 아닌 상태다.
        FT4222_WRONG_I2C_ADDR = 1007,                                  // I2C 주소 오류 상태다.
        FT4222_INVAILD_FUNCTION = 1008,                                // 잘못된 기능 상태다.
        FT4222_INVALID_POINTER = 1009,                                 // 잘못된 포인터 상태다.
        FT4222_EXCEEDED_MAX_TRANSFER_SIZE = 1010,                      // 최대 전송 크기 초과 상태다.
        FT4222_FAILED_TO_READ_DEVICE = 1011,                           // 장치 Read 실패 상태다.
        FT4222_I2C_NOT_SUPPORTED_IN_THIS_MODE = 1012,                  // 현재 Mode에서 I2C 미지원 상태다.
        FT4222_GPIO_NOT_SUPPORTED_IN_THIS_MODE = 1013,                 // 현재 Mode에서 GPIO 미지원 상태다.
        FT4222_GPIO_EXCEEDED_MAX_PORTNUM = 1014,                       // GPIO Port 번호 초과 상태다.
        FT4222_GPIO_WRITE_NOT_SUPPORTED = 1015,                        // GPIO Write 미지원 상태다.
        FT4222_GPIO_PULLUP_INVALID_IN_INPUTMODE = 1016,                // Input Mode에서 Pull-up 오류 상태다.
        FT4222_GPIO_PULLDOWN_INVALID_IN_INPUTMODE = 1017,              // Input Mode에서 Pull-down 오류 상태다.
        FT4222_GPIO_OPENDRAIN_INVALID_IN_OUTPUTMODE = 1018,            // Output Mode에서 Open Drain 오류 상태다.
        FT4222_INTERRUPT_NOT_SUPPORTED = 1019,                         // Interrupt 미지원 상태다.
        FT4222_GPIO_INPUT_NOT_SUPPORTED = 1020,                        // GPIO Input 미지원 상태다.
        FT4222_EVENT_NOT_SUPPORTED = 1021                              // Event 미지원 상태다.
    }

    internal enum FT4222_ClockRate
    {
        SYS_CLK_60 = 0,                                                // 60MHz 시스템 클럭이다.
        SYS_CLK_24 = 1,                                                // 24MHz 시스템 클럭이다.
        SYS_CLK_48 = 2,                                                // 48MHz 시스템 클럭이다.
        SYS_CLK_80 = 3                                                 // 80MHz 시스템 클럭이다.
    }

    internal enum FT4222_SPIMode
    {
        SPI_IO_NONE = 0,                                               // SPI Line 미설정 상태다.
        SPI_IO_SINGLE = 1,                                             // SPI Single Line Mode다.
        SPI_IO_DUAL = 2,                                               // SPI Dual Line Mode다.
        SPI_IO_QUAD = 4                                                // SPI Quad Line Mode다.
    }

    internal enum FT4222_SPIClock
    {
        CLK_NONE = 0,                                                  // Clock 미설정 상태다.
        CLK_DIV_2 = 1,                                                 // 시스템 클럭 / 2다.
        CLK_DIV_4 = 2,                                                 // 시스템 클럭 / 4다.
        CLK_DIV_8 = 3,                                                 // 시스템 클럭 / 8이다.
        CLK_DIV_16 = 4,                                                // 시스템 클럭 / 16이다.
        CLK_DIV_32 = 5,                                                // 시스템 클럭 / 32다.
        CLK_DIV_64 = 6,                                                // 시스템 클럭 / 64다.
        CLK_DIV_128 = 7,                                               // 시스템 클럭 / 128이다.
        CLK_DIV_256 = 8,                                               // 시스템 클럭 / 256이다.
        CLK_DIV_512 = 9                                                // 시스템 클럭 / 512다.
    }

    internal enum FT4222_SPICPOL
    {
        CLK_IDLE_LOW = 0,                                              // SPI CPOL=0이다.
        CLK_IDLE_HIGH = 1                                              // SPI CPOL=1이다.
    }

    internal enum FT4222_SPICPHA
    {
        CLK_LEADING = 0,                                               // SPI CPHA=0이다.
        CLK_TRAILING = 1                                               // SPI CPHA=1이다.
    }

    internal enum SPI_DrivingStrength
    {
        DS_4MA = 0,                                                    // 4mA Drive 강도다.
        DS_8MA = 1,                                                    // 8mA Drive 강도다.
        DS_12MA = 2,                                                   // 12mA Drive 강도다.
        DS_16MA = 3                                                    // 16mA Drive 강도다.
    }

    internal enum SPI_ChipSelect
    {
        CS_ACTIVE_LOW = 0,                                             // CS Active Low다.
        CS_ACTIVE_HIGH = 1                                             // CS Active High다.
    }

    internal enum GPIO_Port
    {
        GPIO_PORT0 = 0,                                                // Pin13 GPIO0이다.
        GPIO_PORT1 = 1,                                                // Pin14 GPIO1이다.
        GPIO_PORT2 = 2,                                                // Pin15 GPIO2이다.
        GPIO_PORT3 = 3                                                 // Pin16 GPIO3/WAKE_INT이다.
    }

    internal enum GPIO_Dir
    {
        GPIO_OUTPUT = 0,                                               // GPIO Output 방향이다.
        GPIO_INPUT = 1                                                 // GPIO Input 방향이다.
    }

    internal enum GPIO_Trigger
    {
        GPIO_TRIGGER_RISING = 0x01,                                    // Rising Edge Trigger다.
        GPIO_TRIGGER_FALLING = 0x02,                                   // Falling Edge Trigger다.
        GPIO_TRIGGER_LEVEL_HIGH = 0x04,                                // High Level Trigger다.
        GPIO_TRIGGER_LEVEL_LOW = 0x08                                  // Low Level Trigger다.
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct FT4222_Version
    {
        public UInt32 chipVersion;                                     // FT4222 Chip Version이다.
        public UInt32 dllVersion;                                      // LibFT4222 DLL Version이다.
    }
}
```

## HimaxFrame.cs
```csharp
// 파일명: HimaxFrame.cs
// 목적: Himax DSP에서 SPI로 수신한 Header와 Image Payload를 표현하고 파싱한다.
// 기능: 17Byte Header 검증, JPEG/YUV420P Type 판별, Illumi/Similarity/Scene/Occlusion/Blur/Exposure/Gain 계산, 저장 파일명 생성 기능을 제공한다.
// change(add)-hyungchul-20260503-2335

using System;
using System.Globalization;
using System.Text;

namespace HimaxDspFt4222Viewer
{
    internal enum HimaxImageType
    {
        Unknown = 0,                                                   // 알 수 없는 이미지 Type이다.
        Jpeg = 0x01,                                                   // JPEG 이미지 Type이다.
        Yuv420p = 0x16                                                 // YUV420P 이미지 Type이다.
    }

    internal sealed class HimaxFrame
    {
        public const int HeaderLength = 17;                            // Header 전체 길이는 17Byte다.
        public const byte Sync0 = 0xC0;                                // Header Sync 첫 번째 Byte다.
        public const byte Sync1 = 0x5A;                                // Header Sync 두 번째 Byte다.
        public const uint MaxPayloadBytes = 16u * 1024u * 1024u;       // 비정상 Header로 인한 과도한 메모리 할당을 막는 최대 Payload 크기다.

        public HimaxHeader Header { get; private set; }                // 파싱된 Header 정보다.
        public byte[] Payload { get; private set; }                    // JPEG 또는 YUV420P Payload 데이터다.
        public DateTime ReceivedTime { get; private set; }             // Frame 수신 시각이다.

        // 함수명: HimaxFrame
        // 목적 및 기능: Header와 Payload를 보관하는 Frame 객체를 생성한다.
        // 입력 변수: header - 파싱된 Header, payload - 이미지 데이터, receivedTime - 수신 시각
        // 출력 변수: 없음
        // 리턴 값: 생성자이므로 없음
        // change(add)-hyungchul-20260503-2335
        public HimaxFrame(HimaxHeader header, byte[] payload, DateTime receivedTime)
        {
            Header = header;                                           // Header 객체를 저장한다.
            Payload = payload;                                         // Payload 배열을 저장한다.
            ReceivedTime = receivedTime;                               // 수신 시각을 저장한다.
        }
    }

    internal sealed class HimaxHeader
    {
        public byte[] RawBytes { get; private set; }                   // 원본 Header 17Byte다.
        public HimaxImageType Type { get; private set; }               // 이미지 Type이다.
        public byte TypeRaw { get; private set; }                      // 원본 Type Byte다.
        public UInt32 JpegDataSize { get; private set; }               // Header에 기록된 JPEG/YUV Data Size다.
        public byte Illumination { get; private set; }                 // Low illumination 값이다.
        public byte Similarity { get; private set; }                   // Similarity 값이다.
        public byte Scene { get; private set; }                        // Scene 값이다.
        public byte OcclusionProbability { get; private set; }         // Occlusion Probability 값이다.
        public byte BlurValue { get; private set; }                    // Blur 값이다.
        public UInt16 ExposureRaw { get; private set; }                // Exposure Raw 값이다.
        public float ExposureTimeMs { get; private set; }              // Exposure Time ms 변환 값이다.
        public byte AnalogGain { get; private set; }                   // Analog Gain 값이다.
        public float DigitalGain { get; private set; }                 // Digital Gain 변환 값이다.

        // 함수명: Parse
        // 목적 및 기능: 17Byte Header를 검증하고 필드별 값으로 파싱한다.
        // 입력 변수: rawHeader - SPI로 수신한 17Byte Header
        // 출력 변수: 없음
        // 리턴 값: HimaxHeader 객체
        // change(add)-hyungchul-20260503-2335
        public static HimaxHeader Parse(byte[] rawHeader)
        {
            if (rawHeader == null)                                     // Null 입력을 검사한다.
            {
                throw new ArgumentNullException("rawHeader");          // Null이면 예외를 발생시킨다.
            }
            if (rawHeader.Length != HimaxFrame.HeaderLength)           // Header 길이가 17Byte인지 검사한다.
            {
                throw new ArgumentException("Himax Header 길이는 17Byte여야 합니다.", "rawHeader"); // 길이 오류 예외를 발생시킨다.
            }
            if (rawHeader[0] != HimaxFrame.Sync0 || rawHeader[1] != HimaxFrame.Sync1) // Sync Word를 검사한다.
            {
                throw new InvalidOperationException(string.Format("Header SYNC 오류: {0:X2} {1:X2}, 기대값: C0 5A", rawHeader[0], rawHeader[1])); // Sync 오류 예외를 발생시킨다.
            }

            HimaxHeader header = new HimaxHeader();                    // 결과 Header 객체를 생성한다.
            header.RawBytes = new byte[HimaxFrame.HeaderLength];       // 원본 Header 보관 배열을 생성한다.
            Buffer.BlockCopy(rawHeader, 0, header.RawBytes, 0, rawHeader.Length); // 원본 Header를 복사한다.
            header.TypeRaw = rawHeader[2];                             // Type Byte를 저장한다.
            header.Type = DecodeType(rawHeader[2]);                    // Type Byte를 Enum으로 변환한다.
            header.JpegDataSize = ((UInt32)rawHeader[3]) | ((UInt32)rawHeader[4] << 8) | ((UInt32)rawHeader[5] << 16) | ((UInt32)rawHeader[6] << 24); // Little-endian Data Size를 계산한다.
            if (header.JpegDataSize > HimaxFrame.MaxPayloadBytes)      // Payload Size 상한을 검사한다.
            {
                throw new InvalidOperationException(string.Format("Data Size가 너무 큽니다: {0} bytes, 최대 허용: {1} bytes", header.JpegDataSize, HimaxFrame.MaxPayloadBytes)); // 과도한 할당을 방지한다.
            }
            header.Illumination = rawHeader[7];                        // Low illumination 값을 저장한다.
            header.Similarity = rawHeader[8];                          // Similarity 값을 저장한다.
            header.Scene = rawHeader[9];                               // Scene 값을 저장한다.
            header.OcclusionProbability = rawHeader[10];               // Occlusion Probability 값을 저장한다.
            header.BlurValue = rawHeader[11];                          // Blur 값을 저장한다.
            header.ExposureRaw = (UInt16)((rawHeader[12] << 8) | rawHeader[13]); // 요청 계산식대로 Exposure Raw를 Big-endian 형태로 계산한다.
            header.ExposureTimeMs = (header.ExposureRaw * 768.0f) / 24000.0f; // 요청 계산식대로 Exposure Time ms를 계산한다.
            header.AnalogGain = rawHeader[14];                         // Analog Gain 값을 저장한다.
            header.DigitalGain = rawHeader[15] + ((rawHeader[16] >> 2) / 64.0f); // 요청 계산식대로 Digital Gain을 계산한다.
            return header;                                             // 파싱된 Header 객체를 반환한다.
        }

        // 함수명: DecodeType
        // 목적 및 기능: Header Type Byte를 HimaxImageType Enum으로 변환한다.
        // 입력 변수: typeRaw - 원본 Type Byte
        // 출력 변수: 없음
        // 리턴 값: HimaxImageType 값
        // change(add)-hyungchul-20260503-2335
        private static HimaxImageType DecodeType(byte typeRaw)
        {
            if (typeRaw == 0x01)                                       // JPEG Type인지 검사한다.
            {
                return HimaxImageType.Jpeg;                            // JPEG Enum을 반환한다.
            }
            if (typeRaw == 0x16)                                       // YUV420P Type인지 검사한다.
            {
                return HimaxImageType.Yuv420p;                         // YUV420P Enum을 반환한다.
            }
            return HimaxImageType.Unknown;                             // 미지원 Type이면 Unknown을 반환한다.
        }

        // 함수명: GetTypeDisplayText
        // 목적 및 기능: UI에 표시할 Type 문자열을 생성한다.
        // 입력 변수: 없음
        // 출력 변수: 없음
        // 리턴 값: Type 표시 문자열
        // change(add)-hyungchul-20260503-2335
        public string GetTypeDisplayText()
        {
            if (Type == HimaxImageType.Jpeg)                           // JPEG Type인지 검사한다.
            {
                return "0x01 (JPEG)";                                  // JPEG 표시 문자열을 반환한다.
            }
            if (Type == HimaxImageType.Yuv420p)                        // YUV420P Type인지 검사한다.
            {
                return "0x16 (YUV420P)";                               // YUV420P 표시 문자열을 반환한다.
            }
            return string.Format("0x{0:X2} (Unknown)", TypeRaw);       // Unknown Type 표시 문자열을 반환한다.
        }

        // 함수명: ToDebugText
        // 목적 및 기능: Header Raw Hex와 파싱 결과를 Debug TextBox용 문자열로 만든다.
        // 입력 변수: 없음
        // 출력 변수: 없음
        // 리턴 값: Header Debug 문자열
        // change(add)-hyungchul-20260503-2335
        public string ToDebugText()
        {
            StringBuilder builder = new StringBuilder();               // 문자열 조립용 StringBuilder를 생성한다.
            builder.AppendLine("Header Raw Hex:");                    // Raw Hex 제목을 추가한다.
            builder.AppendLine(BytesToHex(RawBytes));                  // Header Raw Hex를 추가한다.
            builder.AppendLine();                                      // 가독성용 빈 줄을 추가한다.
            builder.AppendLine("Header Parsed:");                     // 파싱 결과 제목을 추가한다.
            builder.AppendLine("SYNC                : C0 5A");         // Sync 정보를 추가한다.
            builder.AppendLine("Type                : " + GetTypeDisplayText()); // Type 정보를 추가한다.
            builder.AppendLine("Data Size           : " + JpegDataSize.ToString(CultureInfo.InvariantCulture) + " bytes"); // Data Size를 추가한다.
            builder.AppendLine("Low illumination    : " + Illumination.ToString(CultureInfo.InvariantCulture)); // Illumination을 추가한다.
            builder.AppendLine("Similarity          : " + Similarity.ToString(CultureInfo.InvariantCulture)); // Similarity를 추가한다.
            builder.AppendLine("Scene               : " + Scene.ToString(CultureInfo.InvariantCulture)); // Scene을 추가한다.
            builder.AppendLine("Occlusion Prob      : " + OcclusionProbability.ToString(CultureInfo.InvariantCulture)); // Occlusion을 추가한다.
            builder.AppendLine("Blur Value          : " + BlurValue.ToString(CultureInfo.InvariantCulture)); // Blur를 추가한다.
            builder.AppendLine("Exposure Raw        : " + ExposureRaw.ToString(CultureInfo.InvariantCulture)); // Exposure Raw를 추가한다.
            builder.AppendLine("Exposure Time (ms)  : " + ExposureTimeMs.ToString("0.###", CultureInfo.InvariantCulture)); // Exposure Time을 추가한다.
            builder.AppendLine("Analog Gain         : " + AnalogGain.ToString(CultureInfo.InvariantCulture)); // Analog Gain을 추가한다.
            builder.AppendLine("Digital Gain        : " + DigitalGain.ToString("0.###", CultureInfo.InvariantCulture)); // Digital Gain을 추가한다.
            return builder.ToString();                                // 완성된 문자열을 반환한다.
        }

        // 함수명: CreateSaveFileName
        // 목적 및 기능: 요청한 규칙에 맞는 이미지 저장 파일명을 생성한다.
        // 입력 변수: receivedTime - 저장 기준 시각, extensionWithoutDot - jpg 또는 png 확장자
        // 출력 변수: 없음
        // 리턴 값: 저장 파일명
        // change(add)-hyungchul-20260503-2335
        public string CreateSaveFileName(DateTime receivedTime, string extensionWithoutDot)
        {
            string timestamp = receivedTime.ToString("yyyyMMdd_HHmmss_fff", CultureInfo.InvariantCulture); // 날짜_시간 문자열을 만든다.
            string exposure = ExposureTimeMs.ToString("0.###", CultureInfo.InvariantCulture); // Exposure Time 문자열을 만든다.
            string digitalGain = DigitalGain.ToString("0.###", CultureInfo.InvariantCulture); // Digital Gain 문자열을 만든다.
            string fileName = string.Format(CultureInfo.InvariantCulture, "{0}_illu_{1}_simi_{2}_scen_{3}_occl_{4}_blur_{5}_expo_{6}_A_{7}_D_{8}.{9}", timestamp, Illumination, Similarity, Scene, OcclusionProbability, BlurValue, exposure, AnalogGain, digitalGain, extensionWithoutDot); // 요청 규칙대로 파일명을 만든다.
            return SanitizeFileName(fileName);                         // 파일명 금지 문자를 제거한 뒤 반환한다.
        }

        // 함수명: BytesToHex
        // 목적 및 기능: Byte 배열을 공백 구분 Hex 문자열로 변환한다.
        // 입력 변수: data - 변환할 Byte 배열
        // 출력 변수: 없음
        // 리턴 값: Hex 문자열
        // change(add)-hyungchul-20260503-2335
        private static string BytesToHex(byte[] data)
        {
            if (data == null)                                          // Null 입력을 검사한다.
            {
                return string.Empty;                                   // Null이면 빈 문자열을 반환한다.
            }
            StringBuilder builder = new StringBuilder(data.Length * 3); // Hex 문자열 길이에 맞춰 Builder를 생성한다.
            for (int index = 0; index < data.Length; index++)          // 모든 Byte를 순회한다.
            {
                if (index > 0)                                         // 첫 Byte가 아니면 공백을 추가한다.
                {
                    builder.Append(' ');                               // Byte 사이 공백을 추가한다.
                }
                builder.Append(data[index].ToString("X2", CultureInfo.InvariantCulture)); // Byte를 2자리 Hex로 추가한다.
            }
            return builder.ToString();                                 // 완성된 Hex 문자열을 반환한다.
        }

        // 함수명: SanitizeFileName
        // 목적 및 기능: Windows 파일명으로 사용할 수 없는 문자를 '_'로 치환한다.
        // 입력 변수: fileName - 원본 파일명
        // 출력 변수: 없음
        // 리턴 값: 안전한 파일명
        // change(add)-hyungchul-20260503-2335
        private static string SanitizeFileName(string fileName)
        {
            char[] invalid = System.IO.Path.GetInvalidFileNameChars(); // Windows 파일명 금지 문자 목록을 얻는다.
            char[] chars = fileName.ToCharArray();                     // 문자열을 수정 가능한 문자 배열로 변환한다.
            for (int index = 0; index < chars.Length; index++)         // 모든 문자를 순회한다.
            {
                if (Array.IndexOf<char>(invalid, chars[index]) >= 0)   // 금지 문자인지 검사한다.
                {
                    chars[index] = '_';                                // 금지 문자는 '_'로 치환한다.
                }
            }
            return new string(chars);                                  // 안전한 문자열을 반환한다.
        }
    }
}
```

## HimaxImageConverter.cs
```csharp
// 파일명: HimaxImageConverter.cs
// 목적: HimaxFrame Payload를 WinForms PictureBox에서 표시 가능한 Bitmap으로 변환한다.
// 기능: JPEG Decode, YUV420P Planar 데이터를 RGB888(Bitmap 24bpp BGR 메모리 배치)로 변환한다.
// change(add)-hyungchul-20260503-2335

using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;

namespace HimaxDspFt4222Viewer
{
    internal static class HimaxImageConverter
    {
        // 함수명: CreateBitmap
        // 목적 및 기능: Frame Type에 따라 JPEG 또는 YUV420P Payload를 Bitmap으로 변환한다.
        // 입력 변수: frame - 수신 Frame, width - YUV420P Width, height - YUV420P Height
        // 출력 변수: 없음
        // 리턴 값: 표시 가능한 Bitmap
        // change(add)-hyungchul-20260503-2335
        internal static Bitmap CreateBitmap(HimaxFrame frame, int width, int height)
        {
            if (frame == null)                                         // Frame Null 여부를 검사한다.
            {
                throw new ArgumentNullException("frame");              // Null이면 예외를 발생시킨다.
            }
            if (frame.Header.Type == HimaxImageType.Jpeg)              // JPEG Type인지 검사한다.
            {
                return CreateBitmapFromJpeg(frame.Payload);            // JPEG Payload를 Bitmap으로 변환한다.
            }
            if (frame.Header.Type == HimaxImageType.Yuv420p)           // YUV420P Type인지 검사한다.
            {
                return CreateBitmapFromYuv420p(frame.Payload, width, height); // YUV420P Payload를 Bitmap으로 변환한다.
            }
            throw new NotSupportedException("지원하지 않는 이미지 Type입니다: " + frame.Header.GetTypeDisplayText()); // 미지원 Type이면 예외를 발생시킨다.
        }

        // 함수명: CreateBitmapFromJpeg
        // 목적 및 기능: JPEG Byte 배열을 Bitmap으로 Decode한다.
        // 입력 변수: jpegBytes - JPEG 데이터
        // 출력 변수: 없음
        // 리턴 값: Decode된 Bitmap
        // change(add)-hyungchul-20260503-2335
        private static Bitmap CreateBitmapFromJpeg(byte[] jpegBytes)
        {
            // change(add)-hyungchul-20260505-0135 시작: Viewer와 파일 저장이 동일한 JPEG 보정 데이터를 사용하도록 공통 Normalize 함수를 사용한다.
            byte[] normalizedJpeg = NormalizeJpegForFile(jpegBytes);   // SOI/EOI 기준으로 파일 저장 가능한 JPEG Byte 배열을 만든다.
            try                                                       // GDI+ Decode 오류를 상세 메시지로 바꾸기 위한 보호 구문이다.
            {
                using (MemoryStream stream = new MemoryStream(normalizedJpeg, false)) // JPEG Byte 배열을 Stream으로 감싼다.
                {
                    using (Image image = Image.FromStream(stream, false, false)) // GDI+로 JPEG를 Decode한다. 일부 임베디드 JPEG 호환성을 위해 검증은 완화한다.
                    {
                        return new Bitmap(image);                       // 원본 Stream에 의존하지 않도록 Bitmap을 복사해 반환한다.
                    }
                }
            }
            catch (ArgumentException ex)                               // GDI+에서 JPEG 형식 오류가 발생했는지 검사한다.
            {
                throw new InvalidDataException("JPEG Decode 실패: GDI+가 유효한 JPEG로 인식하지 못했습니다. Normalized First32=" + BytesToHex(normalizedJpeg, 0, Math.Min(32, normalizedJpeg.Length)) + ", Normalized Last32=" + BytesToHex(normalizedJpeg, Math.Max(0, normalizedJpeg.Length - 32), Math.Min(32, normalizedJpeg.Length)), ex); // Decode 실패 상세 예외를 발생시킨다.
            }
            // change(add)-hyungchul-20260505-0135 끝
        }

        // 함수명: NormalizeJpegForFile
        // 목적 및 기능: SPI Payload 안에서 실제 JPEG 구간만 잘라 파일 저장과 Viewer Decode에 사용할 수 있는 Byte 배열을 만든다.
        // 입력 변수: jpegBytes - HimaxDSP에서 수신한 JPEG Payload 원본 Byte 배열
        // 출력 변수: 없음
        // 리턴 값: FF D8로 시작하고 가능하면 FF D9로 끝나도록 보정된 JPEG Byte 배열
        // change(add)-hyungchul-20260505-0135
        internal static byte[] NormalizeJpegForFile(byte[] jpegBytes)
        {
            if (jpegBytes == null || jpegBytes.Length == 0)            // JPEG 데이터 유효성을 검사한다.
            {
                throw new InvalidDataException("JPEG Payload가 비어 있습니다."); // 빈 Payload 예외를 발생시킨다.
            }

            int soiOffset = FindMarker(jpegBytes, 0, jpegBytes.Length, 0xFF, 0xD8); // JPEG 시작 Marker FF D8 위치를 찾는다.
            if (soiOffset < 0)                                      // JPEG 시작 Marker가 없는지 검사한다.
            {
                throw new InvalidDataException("JPEG SOI(FF D8)를 찾지 못했습니다. Payload First32=" + BytesToHex(jpegBytes, 0, Math.Min(32, jpegBytes.Length))); // SOI 없음 예외를 발생시킨다.
            }

            int eoiOffset = FindLastMarker(jpegBytes, soiOffset + 2, jpegBytes.Length - (soiOffset + 2), 0xFF, 0xD9); // JPEG 종료 Marker FF D9를 뒤쪽 우선으로 찾는다.
            int copyLength = jpegBytes.Length - soiOffset;            // SOI부터 끝까지의 기본 복사 길이를 계산한다.
            if (eoiOffset >= soiOffset)                               // EOI가 SOI 뒤에 있는지 검사한다.
            {
                copyLength = (eoiOffset - soiOffset) + 2;             // EOI까지로 JPEG 길이를 제한한다.
            }

            byte[] normalizedJpeg = new byte[copyLength];             // 보정된 JPEG 배열을 생성한다.
            Buffer.BlockCopy(jpegBytes, soiOffset, normalizedJpeg, 0, copyLength); // SOI 기준으로 JPEG 데이터를 복사한다.

            if (normalizedJpeg.Length < 2 || normalizedJpeg[0] != 0xFF || normalizedJpeg[1] != 0xD8) // 저장 JPEG 시작 Marker를 재검증한다.
            {
                throw new InvalidDataException("JPEG Normalize 실패: 보정 후 SOI가 없습니다."); // 비정상 보정 예외를 발생시킨다.
            }

            return normalizedJpeg;                                    // 보정된 JPEG Byte 배열을 반환한다.
        }

        // 함수명: CreateBitmapFromYuv420p
        // 목적 및 기능: YUV420P Planar 데이터를 RGB888 Bitmap으로 변환한다.
        // 입력 변수: yuvBytes - Y plane + U plane + V plane, width - 해상도 Width, height - 해상도 Height
        // 출력 변수: 없음
        // 리턴 값: RGB888 Bitmap
        // change(add)-hyungchul-20260503-2335
        private static Bitmap CreateBitmapFromYuv420p(byte[] yuvBytes, int width, int height)
        {
            if (width <= 0 || height <= 0)                             // 해상도 값이 양수인지 검사한다.
            {
                throw new ArgumentException("Width/Height는 1 이상이어야 합니다."); // 잘못된 해상도 예외를 발생시킨다.
            }
            if ((width % 2) != 0 || (height % 2) != 0)                 // YUV420P는 짝수 해상도가 필요하다.
            {
                throw new ArgumentException("YUV420P Width/Height는 짝수여야 합니다."); // 홀수 해상도 예외를 발생시킨다.
            }
            int ySize = checked(width * height);                       // Y Plane 크기를 계산한다.
            int uvSize = ySize / 4;                                    // U/V Plane 각각의 크기를 계산한다.
            int expectedSize = ySize + uvSize + uvSize;                // 전체 YUV420P 크기를 계산한다.
            if (yuvBytes == null || yuvBytes.Length < expectedSize)    // Payload 크기를 검사한다.
            {
                throw new InvalidDataException(string.Format("YUV420P Payload 크기 부족: 수신={0}, 필요={1}", yuvBytes == null ? 0 : yuvBytes.Length, expectedSize)); // 크기 부족 예외를 발생시킨다.
            }

            Bitmap bitmap = new Bitmap(width, height, PixelFormat.Format24bppRgb); // RGB888에 대응되는 24bpp Bitmap을 생성한다.
            Rectangle rect = new Rectangle(0, 0, width, height);        // Bitmap 전체 영역을 지정한다.
            BitmapData data = bitmap.LockBits(rect, ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb); // Bitmap 메모리를 잠근다.
            try                                                        // LockBits 해제를 보장하기 위한 보호 구문이다.
            {
                int stride = data.Stride;                              // Bitmap 한 줄의 실제 Byte 폭을 얻는다.
                byte[] rgb = new byte[stride * height];                // Bitmap 전체 RGB 버퍼를 생성한다.
                int uOffset = ySize;                                   // U Plane 시작 위치다.
                int vOffset = ySize + uvSize;                          // V Plane 시작 위치다.

                for (int y = 0; y < height; y++)                       // 모든 행을 순회한다.
                {
                    int rowOffset = y * stride;                        // RGB 출력 행 시작 위치를 계산한다.
                    int yRowOffset = y * width;                        // Y Plane 행 시작 위치를 계산한다.
                    int uvRowOffset = (y / 2) * (width / 2);           // U/V Plane 행 시작 위치를 계산한다.
                    for (int x = 0; x < width; x++)                    // 모든 열을 순회한다.
                    {
                        int yValue = yuvBytes[yRowOffset + x];         // Y 값을 읽는다.
                        int uvIndex = uvRowOffset + (x / 2);           // 2x2 블록에 해당하는 U/V 인덱스를 계산한다.
                        int uValue = yuvBytes[uOffset + uvIndex] - 128; // U 값을 signed offset으로 변환한다.
                        int vValue = yuvBytes[vOffset + uvIndex] - 128; // V 값을 signed offset으로 변환한다.

                        int r = ClampToByte(yValue + ((1436 * vValue) >> 10)); // BT.601 근사식으로 R 값을 계산한다.
                        int g = ClampToByte(yValue - ((352 * uValue + 731 * vValue) >> 10)); // BT.601 근사식으로 G 값을 계산한다.
                        int b = ClampToByte(yValue + ((1815 * uValue) >> 10)); // BT.601 근사식으로 B 값을 계산한다.

                        int rgbIndex = rowOffset + (x * 3);            // 24bpp Bitmap의 픽셀 시작 위치를 계산한다.
                        rgb[rgbIndex + 0] = (byte)b;                   // Windows 24bpp 메모리 순서에 맞게 B 값을 쓴다.
                        rgb[rgbIndex + 1] = (byte)g;                   // Windows 24bpp 메모리 순서에 맞게 G 값을 쓴다.
                        rgb[rgbIndex + 2] = (byte)r;                   // Windows 24bpp 메모리 순서에 맞게 R 값을 쓴다.
                    }
                }

                Marshal.Copy(rgb, 0, data.Scan0, rgb.Length);          // 관리 버퍼를 Bitmap Native 메모리로 복사한다.
            }
            finally                                                    // 예외 여부와 무관하게 실행한다.
            {
                bitmap.UnlockBits(data);                               // Bitmap 메모리 잠금을 해제한다.
            }
            return bitmap;                                             // 변환된 Bitmap을 반환한다.
        }

        // 함수명: FindMarker
        // 목적 및 기능: Byte 배열에서 2Byte Marker 위치를 찾는다.
        // 입력 변수: data - 원본 Byte 배열, start - 검색 시작 위치, length - 검색 길이, marker0/marker1 - 찾을 Marker 값
        // 출력 변수: 없음
        // 리턴 값: Marker 시작 Offset, 없으면 -1
        // change(add)-hyungchul-20260504-1425
        private static int FindMarker(byte[] data, int start, int length, byte marker0, byte marker1)
        {
            if (data == null || data.Length < 2)                       // 검색 가능한 길이인지 검사한다.
            {
                return -1;                                             // 찾지 못한 것으로 반환한다.
            }
            if (start < 0)                                             // 시작 Offset이 음수인지 검사한다.
            {
                start = 0;                                             // 0으로 보정한다.
            }
            int end = Math.Min(data.Length - 1, start + Math.Max(0, length) - 1); // 검색 종료 위치를 계산한다.
            for (int index = start; index < end; index++)              // 검색 범위를 순회한다.
            {
                if (data[index] == marker0 && data[index + 1] == marker1) // Marker가 일치하는지 검사한다.
                {
                    return index;                                      // Marker 위치를 반환한다.
                }
            }
            return -1;                                                 // Marker를 찾지 못하면 -1을 반환한다.
        }

        // 함수명: FindLastMarker
        // 목적 및 기능: Byte 배열에서 2Byte Marker의 마지막 위치를 찾는다.
        // 입력 변수: data - 원본 Byte 배열, start - 검색 시작 위치, length - 검색 길이, marker0/marker1 - 찾을 Marker 값
        // 출력 변수: 없음
        // 리턴 값: Marker 시작 Offset, 없으면 -1
        // change(add)-hyungchul-20260505-0135
        private static int FindLastMarker(byte[] data, int start, int length, byte marker0, byte marker1)
        {
            if (data == null || data.Length < 2)                       // 검색 가능한 길이인지 검사한다.
            {
                return -1;                                             // 찾지 못한 것으로 반환한다.
            }
            if (start < 0)                                             // 시작 Offset이 음수인지 검사한다.
            {
                start = 0;                                             // 0으로 보정한다.
            }
            int endExclusive = Math.Min(data.Length, start + Math.Max(0, length)); // 검색 종료 위치 다음을 계산한다.
            for (int index = endExclusive - 2; index >= start; index--) // 뒤에서부터 검색 범위를 순회한다.
            {
                if (data[index] == marker0 && data[index + 1] == marker1) // Marker가 일치하는지 검사한다.
                {
                    return index;                                      // Marker 위치를 반환한다.
                }
            }
            return -1;                                                 // Marker를 찾지 못하면 -1을 반환한다.
        }

        // 함수명: BytesToHex
        // 목적 및 기능: 예외 메시지용으로 Byte 배열 일부를 Hex 문자열로 변환한다.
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
            int actualCount = Math.Min(count, data.Length - offset);     // 실제 변환 길이를 계산한다.
            char[] chars = new char[(actualCount * 3) - 1];              // "XX XX" 형태 문자 배열을 생성한다.
            const string hex = "0123456789ABCDEF";                      // Hex 변환 테이블을 정의한다.
            for (int index = 0; index < actualCount; index++)            // 변환할 Byte 수만큼 반복한다.
            {
                byte value = data[offset + index];                       // 현재 Byte를 읽는다.
                int charIndex = index * 3;                               // 출력 위치를 계산한다.
                chars[charIndex] = hex[value >> 4];                      // 상위 Nibble을 기록한다.
                chars[charIndex + 1] = hex[value & 0x0F];                // 하위 Nibble을 기록한다.
                if (index != actualCount - 1)                            // 마지막 Byte가 아닌지 검사한다.
                {
                    chars[charIndex + 2] = ' ';                          // 공백을 추가한다.
                }
            }
            return new string(chars);                                    // Hex 문자열을 반환한다.
        }

        // 함수명: ClampToByte
        // 목적 및 기능: RGB 계산 결과를 0~255 범위로 제한한다.
        // 입력 변수: value - 제한할 정수 값
        // 출력 변수: 없음
        // 리턴 값: 0~255 범위 정수
        // change(add)-hyungchul-20260503-2335
        private static int ClampToByte(int value)
        {
            if (value < 0)                                             // 0보다 작은지 검사한다.
            {
                return 0;                                              // 음수는 0으로 제한한다.
            }
            if (value > 255)                                           // 255보다 큰지 검사한다.
            {
                return 255;                                            // 255 초과는 255로 제한한다.
            }
            return value;                                              // 범위 내 값은 그대로 반환한다.
        }
    }
}
```

## AsyncImageSaver.cs
```csharp
// 파일명: AsyncImageSaver.cs
// 목적: 이미지 파일 저장을 UI Thread와 SPI 수신 Thread에서 분리한다.
// 기능: JPEG Byte 저장과 PNG Bitmap 저장을 Bounded Queue 기반 Background Worker에서 처리하여 장시간 저장 시 UI Freeze와 메모리 증가를 방지한다.
// change(add)-hyungchul-20260503-2335

using System;
using System.Collections.Concurrent;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace HimaxDspFt4222Viewer
{
    internal sealed class AsyncImageSaver : IDisposable
    {
        private readonly BlockingCollection<SaveJob> _queue;           // 저장 작업을 담는 제한 크기 Queue다.
        private readonly CancellationTokenSource _cts;                 // 저장 Worker 종료용 CancellationTokenSource다.
        private readonly Task _workerTask;                             // 저장 Worker Task다.
        private volatile bool _disposed;                               // Dispose 완료 여부다.

        public event EventHandler<string> LogGenerated;                // 저장 결과를 UI에 알리는 Log Event다.

        // 함수명: AsyncImageSaver
        // 목적 및 기능: 저장 Queue와 Background Worker를 생성한다.
        // 입력 변수: boundedCapacity - Queue 최대 작업 개수
        // 출력 변수: 없음
        // 리턴 값: 생성자이므로 없음
        // change(add)-hyungchul-20260503-2335
        public AsyncImageSaver(int boundedCapacity)
        {
            if (boundedCapacity <= 0)                                  // Queue 크기 유효성을 검사한다.
            {
                boundedCapacity = 8;                                   // 잘못된 값이면 기본값 8을 사용한다.
            }
            _queue = new BlockingCollection<SaveJob>(boundedCapacity); // 지정 크기의 Bounded Queue를 생성한다.
            _cts = new CancellationTokenSource();                      // Worker 종료 토큰을 생성한다.
            _workerTask = Task.Factory.StartNew(WorkerLoop, _cts.Token, TaskCreationOptions.LongRunning, TaskScheduler.Default); // 장기 실행 저장 Worker를 시작한다.
        }

        // 함수명: TryEnqueueJpeg
        // 목적 및 기능: JPEG 저장 작업을 Queue에 추가한다.
        // 입력 변수: jpegBytes - 저장할 JPEG 데이터, filePath - 저장 경로
        // 출력 변수: 없음
        // 리턴 값: Queue 추가 성공 여부
        // change(add)-hyungchul-20260503-2335
        public bool TryEnqueueJpeg(byte[] jpegBytes, string filePath)
        {
            if (_disposed)                                             // 이미 Dispose 되었는지 검사한다.
            {
                return false;                                          // Dispose 후에는 작업을 받지 않는다.
            }
            if (jpegBytes == null || jpegBytes.Length == 0)            // JPEG 데이터 유효성을 검사한다.
            {
                RaiseLog("JPEG 저장 생략: Payload가 비어 있습니다."); // 사용자에게 저장 생략 사유를 알린다.
                return false;                                          // 실패를 반환한다.
            }
            SaveJob job = SaveJob.CreateJpeg(jpegBytes, filePath);     // JPEG 저장 작업 객체를 만든다.
            bool added = _queue.TryAdd(job);                           // Queue가 꽉 찬 경우 대기하지 않고 실패시킨다.
            if (!added)                                                // Queue 추가 실패 여부를 검사한다.
            {
                RaiseLog("저장 Queue가 가득 차서 JPEG Frame 저장을 생략했습니다."); // UI Freeze 방지를 위해 저장을 생략했음을 알린다.
            }
            return added;                                              // Queue 추가 성공 여부를 반환한다.
        }

        // 함수명: TryEnqueuePng
        // 목적 및 기능: PNG 저장용 Bitmap 작업을 Queue에 추가한다.
        // 입력 변수: bitmapForSaving - 저장 Worker가 소유할 Bitmap, filePath - 저장 경로
        // 출력 변수: 없음
        // 리턴 값: Queue 추가 성공 여부
        // change(add)-hyungchul-20260503-2335
        public bool TryEnqueuePng(Bitmap bitmapForSaving, string filePath)
        {
            if (_disposed)                                             // 이미 Dispose 되었는지 검사한다.
            {
                if (bitmapForSaving != null)                           // 전달된 Bitmap이 있으면 해제한다.
                {
                    bitmapForSaving.Dispose();                         // 메모리 누수를 막기 위해 Bitmap을 해제한다.
                }
                return false;                                          // 실패를 반환한다.
            }
            if (bitmapForSaving == null)                               // Bitmap 유효성을 검사한다.
            {
                RaiseLog("PNG 저장 생략: Bitmap이 NULL입니다.");       // 사용자에게 저장 생략 사유를 알린다.
                return false;                                          // 실패를 반환한다.
            }
            SaveJob job = SaveJob.CreatePng(bitmapForSaving, filePath);// PNG 저장 작업 객체를 만든다.
            bool added = _queue.TryAdd(job);                           // Queue가 꽉 찬 경우 대기하지 않고 실패시킨다.
            if (!added)                                                // Queue 추가 실패 여부를 검사한다.
            {
                bitmapForSaving.Dispose();                             // Worker가 소유하지 못한 Bitmap은 즉시 해제한다.
                RaiseLog("저장 Queue가 가득 차서 PNG Frame 저장을 생략했습니다."); // UI Freeze 방지를 위해 저장을 생략했음을 알린다.
            }
            return added;                                              // Queue 추가 성공 여부를 반환한다.
        }

        // 함수명: WorkerLoop
        // 목적 및 기능: Queue에서 저장 작업을 꺼내 실제 파일 저장을 수행한다.
        // 입력 변수: 없음
        // 출력 변수: 없음
        // 리턴 값: 없음
        // change(add)-hyungchul-20260503-2335
        private void WorkerLoop()
        {
            try                                                        // Worker 전체 예외를 보호한다.
            {
                foreach (SaveJob job in _queue.GetConsumingEnumerable(_cts.Token)) // 작업이 들어올 때까지 대기하고 순차 처리한다.
                {
                    ProcessJob(job);                                   // 개별 저장 작업을 처리한다.
                }
            }
            catch (OperationCanceledException)                         // 정상적인 취소 예외를 처리한다.
            {
            }
            catch (ObjectDisposedException)                            // Dispose 중 발생 가능한 예외를 처리한다.
            {
            }
        }

        // 함수명: ProcessJob
        // 목적 및 기능: JPEG 또는 PNG 저장 작업 하나를 처리한다.
        // 입력 변수: job - 저장 작업
        // 출력 변수: 없음
        // 리턴 값: 없음
        // change(add)-hyungchul-20260503-2335
        private void ProcessJob(SaveJob job)
        {
            try                                                        // 파일 저장 중 발생 가능한 예외를 보호한다.
            {
                string directory = Path.GetDirectoryName(job.FilePath); // 저장 폴더 경로를 얻는다.
                if (!string.IsNullOrEmpty(directory))                  // 폴더 경로가 유효한지 검사한다.
                {
                    Directory.CreateDirectory(directory);               // 폴더가 없으면 생성한다.
                }

                if (job.Kind == SaveJobKind.Jpeg)                      // JPEG 저장 작업인지 검사한다.
                {
                    File.WriteAllBytes(job.FilePath, job.JpegBytes);   // JPEG Byte를 그대로 파일로 저장한다.
                }
                else if (job.Kind == SaveJobKind.Png)                  // PNG 저장 작업인지 검사한다.
                {
                    using (Bitmap bitmap = job.BitmapForSaving)        // Worker가 소유한 Bitmap을 저장 후 해제한다.
                    {
                        bitmap.Save(job.FilePath, ImageFormat.Png);    // Bitmap을 손실 없는 PNG 파일로 저장한다.
                    }
                }

                RaiseLog("이미지 저장 완료: " + job.FilePath);        // 저장 완료 로그를 발생시킨다.
            }
            catch (Exception ex)                                       // 저장 중 오류를 처리한다.
            {
                if (job.BitmapForSaving != null)                       // 오류 중 Bitmap이 아직 있으면 해제한다.
                {
                    job.BitmapForSaving.Dispose();                     // Bitmap 메모리 누수를 방지한다.
                }
                RaiseLog("이미지 저장 실패: " + ex.Message);          // 저장 실패 로그를 발생시킨다.
            }
        }

        // 함수명: RaiseLog
        // 목적 및 기능: 저장 Worker Log Event를 안전하게 발생시킨다.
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

        // 함수명: Dispose
        // 목적 및 기능: 저장 Worker를 종료하고 Queue 리소스를 해제한다.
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
            _queue.CompleteAdding();                                   // Queue에 더 이상 작업을 추가하지 않음을 알린다.
            _cts.Cancel();                                             // Worker 취소를 요청한다.
            try                                                        // Worker 종료 대기를 보호한다.
            {
                _workerTask.Wait(1000);                                // 최대 1초 동안 Worker 종료를 기다린다.
            }
            catch                                                      // 종료 중 예외는 무시한다.
            {
            }
            _queue.Dispose();                                          // Queue 리소스를 해제한다.
            _cts.Dispose();                                            // CancellationTokenSource 리소스를 해제한다.
        }
    }

    internal enum SaveJobKind
    {
        Jpeg = 0,                                                       // JPEG 저장 작업이다.
        Png = 1                                                        // PNG 저장 작업이다.
    }

    internal sealed class SaveJob
    {
        public SaveJobKind Kind;                                       // 저장 작업 종류다.
        public byte[] JpegBytes;                                       // JPEG 저장 데이터다.
        public Bitmap BitmapForSaving;                                 // PNG 저장용 Bitmap이다.
        public string FilePath;                                        // 저장 파일 경로다.

        // 함수명: CreateJpeg
        // 목적 및 기능: JPEG 저장 작업 객체를 생성한다.
        // 입력 변수: jpegBytes - JPEG 데이터, filePath - 저장 경로
        // 출력 변수: 없음
        // 리턴 값: SaveJob 객체
        // change(add)-hyungchul-20260503-2335
        public static SaveJob CreateJpeg(byte[] jpegBytes, string filePath)
        {
            SaveJob job = new SaveJob();                               // 새 저장 작업 객체를 생성한다.
            job.Kind = SaveJobKind.Jpeg;                               // 작업 종류를 JPEG로 설정한다.
            job.JpegBytes = jpegBytes;                                 // JPEG Byte 배열 참조를 저장한다.
            job.FilePath = filePath;                                   // 저장 경로를 저장한다.
            return job;                                                // 완성된 작업 객체를 반환한다.
        }

        // 함수명: CreatePng
        // 목적 및 기능: PNG 저장 작업 객체를 생성한다.
        // 입력 변수: bitmap - 저장할 Bitmap, filePath - 저장 경로
        // 출력 변수: 없음
        // 리턴 값: SaveJob 객체
        // change(add)-hyungchul-20260503-2335
        public static SaveJob CreatePng(Bitmap bitmap, string filePath)
        {
            SaveJob job = new SaveJob();                               // 새 저장 작업 객체를 생성한다.
            job.Kind = SaveJobKind.Png;                                // 작업 종류를 PNG로 설정한다.
            job.BitmapForSaving = bitmap;                              // Worker가 소유할 Bitmap을 저장한다.
            job.FilePath = filePath;                                   // 저장 경로를 저장한다.
            return job;                                                // 완성된 작업 객체를 반환한다.
        }
    }
}
```

## Ft4222Controller.cs
```csharp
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
```

## MainForm.cs
```csharp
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
```

## App.config
```xml
<?xml version="1.0" encoding="utf-8" ?>
<configuration>
  <startup>
    <supportedRuntime version="v4.0" sku=".NETFramework,Version=v4.6.1" />
  </startup>
</configuration>
```

## HimaxDspFt4222Viewer.csproj
```xml
<?xml version="1.0" encoding="utf-8"?>
<Project ToolsVersion="15.0" xmlns="http://schemas.microsoft.com/developer/msbuild/2003">
  <PropertyGroup>
    <Configuration Condition=" '$(Configuration)' == '' ">Debug</Configuration>
    <Platform Condition=" '$(Platform)' == '' ">x64</Platform>
    <ProjectGuid>{3AC3042A-CA72-4E7E-AED7-4538652EA32C}</ProjectGuid>
    <OutputType>WinExe</OutputType>
    <RootNamespace>HimaxDspFt4222Viewer</RootNamespace>
    <AssemblyName>HimaxDspFt4222Viewer</AssemblyName>
    <TargetFrameworkVersion>v4.6.1</TargetFrameworkVersion>
    <FileAlignment>512</FileAlignment>
    <AutoGenerateBindingRedirects>true</AutoGenerateBindingRedirects>
  </PropertyGroup>
  <PropertyGroup Condition=" '$(Configuration)|$(Platform)' == 'Debug|x64' ">
    <PlatformTarget>x64</PlatformTarget>
    <DebugSymbols>true</DebugSymbols>
    <DebugType>full</DebugType>
    <Optimize>false</Optimize>
    <OutputPath>bin\x64\Debug\</OutputPath>
    <DefineConstants>DEBUG;TRACE</DefineConstants>
    <ErrorReport>prompt</ErrorReport>
    <WarningLevel>4</WarningLevel>
    <Prefer32Bit>false</Prefer32Bit>
  </PropertyGroup>
  <PropertyGroup Condition=" '$(Configuration)|$(Platform)' == 'Release|x64' ">
    <PlatformTarget>x64</PlatformTarget>
    <DebugType>pdbonly</DebugType>
    <Optimize>true</Optimize>
    <OutputPath>bin\x64\Release\</OutputPath>
    <DefineConstants>TRACE</DefineConstants>
    <ErrorReport>prompt</ErrorReport>
    <WarningLevel>4</WarningLevel>
    <Prefer32Bit>false</Prefer32Bit>
  </PropertyGroup>
  <ItemGroup>
    <Reference Include="System" />
    <Reference Include="System.Core" />
    <Reference Include="System.Drawing" />
    <Reference Include="System.Windows.Forms" />
  </ItemGroup>
  <ItemGroup>
    <Compile Include="Program.cs" />
    <Compile Include="Ft4222Native.cs" />
    <Compile Include="Ft4222Controller.cs" />
    <Compile Include="HimaxFrame.cs" />
    <Compile Include="HimaxImageConverter.cs" />
    <Compile Include="AsyncImageSaver.cs" />
    <Compile Include="MainForm.cs" />
    <Compile Include="Properties\AssemblyInfo.cs" />
  </ItemGroup>
  <ItemGroup>
    <None Include="App.config" />
  </ItemGroup>
  <Import Project="$(MSBuildToolsPath)\Microsoft.CSharp.targets" />
  <Target Name="AfterBuild">
    <ItemGroup>
      <VendorDlls Include="$(SolutionDir)vendor_dlls\*.dll" />
    </ItemGroup>
    <Copy SourceFiles="@(VendorDlls)" DestinationFolder="$(OutputPath)" SkipUnchangedFiles="true" Condition="'@(VendorDlls)' != ''" />
  </Target>
</Project>
```
