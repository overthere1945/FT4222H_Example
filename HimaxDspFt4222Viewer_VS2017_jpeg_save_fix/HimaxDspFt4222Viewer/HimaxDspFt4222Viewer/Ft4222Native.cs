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
