# HimaxDspFt4222Viewer

## 1. 프로젝트 목적

이 프로젝트는 Visual Studio 2017에서 바로 열 수 있는 Windows C# WinForms 애플리케이션입니다.

주요 동작은 다음과 같습니다.

1. FT4222H USB 장치를 검색합니다.
2. 사용자가 지정한 Target LocID 기본값 `0x1232`와 일치하는 장치만 연결합니다.
3. 내부적으로 Test Utility 방식과 동일하게 선택 LocID `0x1232`에서 SPI Interface LocID `0x1231`, GPIO Interface LocID `0x1232`를 계산하여 사용합니다.
4. SPI Master / 15MHz / CS Active Low로 설정하며, UI에서 SPI Mode0~Mode3를 선택할 수 있습니다. 기본값은 현재 Header 수신이 성공한 Mode1(CPOL0/CPHA1)입니다.
5. GPIO Rising Edge Interrupt가 발생하면 SPI로 17Byte Header를 읽고, Header의 Data Size만큼 JPEG 또는 YUV420P Payload를 읽습니다.
6. JPEG는 Viewer에 표시하고, YUV420P는 RGB888 Bitmap으로 변환하여 Viewer에 표시합니다.
7. 자동 저장 CheckBox가 선택되어 있으면 JPEG는 `.jpg`, YUV420P는 RGB888 변환 후 무손실 `.png`로 Background Thread에서 저장합니다.

## 2. 프로젝트 구성

```text
HimaxDspFt4222Viewer.sln
HimaxDspFt4222Viewer/
  App.config
  Program.cs
  MainForm.cs
  Ft4222Native.cs
  Ft4222Controller.cs
  HimaxFrame.cs
  HimaxImageConverter.cs
  AsyncImageSaver.cs
  Properties/AssemblyInfo.cs
vendor_dlls/
  README_vendor_dlls.txt
```

각 파일의 역할은 다음과 같습니다.

| 파일 | 역할 |
|---|---|
| Program.cs | WinForms 진입점입니다. |
| MainForm.cs | UI, 장치 선택, Header 표시, Viewer 표시, 저장 CheckBox 처리를 담당합니다. |
| Ft4222Native.cs | ftd2xx.dll, LibFT4222-64.dll P/Invoke 선언을 담당합니다. |
| Ft4222Controller.cs | FT4222 연결, SPI/GPIO 초기화, Interrupt 감시, SPI Read를 담당합니다. |
| HimaxFrame.cs | 17Byte Header 파싱 및 저장 파일명 생성을 담당합니다. |
| HimaxImageConverter.cs | JPEG Decode 및 YUV420P to RGB888 변환을 담당합니다. |
| AsyncImageSaver.cs | 장시간 저장 시 UI Freeze와 메모리 증가를 방지하는 Background 저장 Queue입니다. |

## 3. Visual Studio 2017에서 처음 실행하는 순서

### 3.1. FTDI DLL 준비

이 ZIP에는 업체 DLL을 포함하지 않았습니다. 아래 파일 2개를 `vendor_dlls` 폴더에 복사해 주세요.

```text
vendor_dlls\ftd2xx.dll
vendor_dlls\LibFT4222-64.dll
```

복사 위치 예시는 다음과 같습니다.

```text
HimaxDspFt4222Viewer\vendor_dlls\ftd2xx.dll
HimaxDspFt4222Viewer\vendor_dlls\LibFT4222-64.dll
```

빌드하면 `.csproj`의 `AfterBuild` Target이 `vendor_dlls\*.dll`을 실행 출력 폴더로 복사합니다.

```text
HimaxDspFt4222Viewer\HimaxDspFt4222Viewer\bin\x64\Debug\
```

### 3.2. Solution 열기

1. Visual Studio 2017을 실행합니다.
2. `File > Open > Project/Solution`을 선택합니다.
3. `HimaxDspFt4222Viewer.sln`을 엽니다.
4. 상단 Platform이 `x64`인지 확인합니다.
5. `Build > Build Solution`을 실행합니다.

### 3.3. 실행

1. FT4222H 장치를 PC에 연결합니다.
2. 애플리케이션을 실행합니다.
3. `Refresh`를 누릅니다.
4. USB 목록에서 `LocID:1232` 장치가 선택되는지 확인합니다.
5. `Connect`를 누릅니다.
6. 기본 GPIO 선택은 `Pin16 GPIO3/WAKE_INT`입니다.
7. Himax DSP에서 1초마다 Rising Edge가 오면, UI의 `Read Delay(ms)`만큼 대기 후 Header와 이미지를 읽습니다. 기본값은 50ms입니다.

## 4. Header 파싱 규칙

Header 길이는 17Byte입니다.

| Offset | Field | Size | Endian/계산 |
|---:|---|---:|---|
| 0 | SYNC0 | 1 | `0xC0` |
| 1 | SYNC1 | 1 | `0x5A` |
| 2 | Type | 1 | `0x01=JPEG`, `0x16=YUV420P` |
| 3~6 | JPEG/YUV Data Size | 4 | Little-endian |
| 7 | Low illumination | 1 | 그대로 표시 |
| 8 | Similarity | 1 | 그대로 표시 |
| 9 | Scene | 1 | 그대로 표시 |
| 10 | Occlusion Prob | 1 | 그대로 표시 |
| 11 | blur_value | 1 | 그대로 표시 |
| 12~13 | expose_time | 2 | `(byte12 << 8) \| byte13` 형태로 계산 |
| 14 | Analog_Gain | 1 | 그대로 표시 |
| 15~16 | Digital_Gain | 2 | `byte15 + ((byte16 >> 2) / 64.0f)` |

적용된 계산식은 다음과 같습니다.

```csharp
illumi = header[7];
simi = header[8];
scene = header[9];
occlu = header[10];
blur = header[11];
expose_raw = (header[12] << 8) | header[13];
exposure_time_ms = (expose_raw * 768.0f) / 24000.0f;
a_gain = header[14];
d_gain = header[15] + ((header[16] >> 2) / 64.0f);
```

## 5. 저장 파일명 규칙

자동 저장 CheckBox가 켜져 있으면 다음 규칙으로 저장합니다.

```text
yyyyMMdd_HHmmss_fff_illu_값_simi_값_scen_값_occl_값_blur_값_expo_값_A_값_D_값.jpg
```

YUV420P는 RGB888로 변환 후 PNG로 저장합니다.

```text
yyyyMMdd_HHmmss_fff_illu_값_simi_값_scen_값_occl_값_blur_값_expo_값_A_값_D_값.png
```

## 6. 장시간 자동 저장 시 UI Freeze/메모리 증가 방지 구조

`AsyncImageSaver.cs`에서 다음과 같이 처리합니다.

1. 저장 작업은 UI Thread에서 직접 수행하지 않습니다.
2. 저장 Queue는 최대 8개로 제한되어 있습니다.
3. Queue가 가득 차면 저장 작업을 생략하고 로그를 남깁니다.
4. JPEG는 원본 Byte를 그대로 저장합니다.
5. YUV420P는 Viewer Bitmap과 별도의 Clone Bitmap을 Background Worker가 소유하고, 저장 후 Dispose합니다.
6. Viewer에 표시된 이전 Image는 새 Image로 교체될 때 즉시 Dispose합니다.
7. Log TextBox는 일정 길이를 넘으면 오래된 로그를 제거합니다.

## 7. GPIO Polling 대신 FT Event Notification을 쓰는 방법

`FT4222Controller.cs`는 기본적으로 `FT Event Notification 사용` CheckBox가 켜져 있습니다.

동작 흐름은 다음과 같습니다.

1. GPIO3/Pin16이 선택되어 있으면 `FT_SetEventNotification(_gpioHandle, FT_EVENT_RXCHAR, eventHandle)`을 등록합니다.
2. Capture Thread는 `Thread.Sleep(1)`로 계속 도는 대신 `AutoResetEvent.WaitOne(500)`으로 대기합니다.
3. Event가 발생하면 `FT_GetStatus()`를 호출해 D2XX 상태를 갱신합니다.
4. 이후 `FT4222_GPIO_GetTriggerStatus()` / `FT4222_GPIO_ReadTriggerQueue()` 또는 GPIO3 `FT4222_GPIO_Read()`로 실제 Rising Edge를 확인합니다.
5. Rising Edge가 확인되면 SPI Header+Payload Read를 수행합니다.

주의 사항:

- FTDI 샘플 기준으로 FT4222의 하드웨어 Interrupt는 GPIO3/Pin16에서 가장 안정적으로 사용합니다.
- GPIO0~GPIO2를 선택한 경우에는 Event Notification 대신 Trigger Queue Polling으로 전환될 수 있습니다.
- 이 프로젝트의 Polling은 `Thread.Sleep(1)` 대신 취소 가능한 `WaitOne(5)`를 사용합니다.

## 8. 기본 연결 설정

| 항목 | 값 |
|---|---|
| Target LocID | `0x1232` |
| SPI Interface LocID | `0x1231`로 계산 |
| GPIO Interface LocID | `0x1232`로 계산 |
| SPI Mode | UI 선택 가능, 기본 Mode1(CPOL=0, CPHA=1) |
| SPI Clock | System Clock 60MHz / DIV4 = 15MHz |
| SPI Read Delay | 기본 50ms, UI에서 변경 가능 |
| CS | Active Low |
| Pin15 GPIO2 | 기본 Output Low |
| Pin16 GPIO3 | 기본 Input, Rising Edge Interrupt |
| YUV Width/Height | 기본 640x480, UI에서 변경 가능 |


## 8-1. SPI Mode 선택 옵션

상단 UI의 `SPI Mode` ComboBox에서 다음 값을 선택할 수 있습니다.

| UI 항목 | CPOL | CPHA | FT4222 설정 |
|---|---:|---:|---|
| Mode0(CPOL0/CPHA0) | 0 | 0 | CLK_IDLE_LOW / CLK_LEADING |
| Mode1(CPOL0/CPHA1) | 0 | 1 | CLK_IDLE_LOW / CLK_TRAILING |
| Mode2(CPOL1/CPHA0) | 1 | 0 | CLK_IDLE_HIGH / CLK_LEADING |
| Mode3(CPOL1/CPHA1) | 1 | 1 | CLK_IDLE_HIGH / CLK_TRAILING |

SPI Mode는 Connect 시점에 적용됩니다. 이미 연결된 상태에서 Mode를 바꾸려면 Disconnect 후 다시 Connect해 주세요.

## 9. Debug 확인 포인트

1. Log 창에서 `SPI 설정 완료: Master, Mode1(CPOL0/CPHA1), 15MHz`처럼 사용자가 선택한 SPI Mode가 출력되는지 확인합니다.
2. Log 창에서 `GPIO 방향: ... Pin16=GPIO_INPUT`이 출력되는지 확인합니다.
3. Interrupt 발생 시 `GPIO Rising Edge 감지` 또는 `GPIO3 Event Notification 감지`가 출력되는지 확인합니다.
4. Header Debug TextBox에서 Raw Header가 `C0 5A`로 시작하는지 확인합니다.
5. JPEG가 표시되지 않으면 Log의 `JPEG Payload Debug: First16=..., Last16=...`를 확인합니다. 유효한 JPEG라면 일반적으로 SOI `FF D8`와 EOI `FF D9` Marker가 있어야 합니다. 코드에서는 SOI/EOI 기준으로 Payload를 보정하고 실패 시 상세 Hex를 출력합니다.
6. YUV420P가 색상 이상이면 Himax DSP의 YUV Range가 full-range인지 limited-range인지 확인하고 `HimaxImageConverter.cs`의 변환식을 조정합니다.

## 10. Beyond Compare 적용 참고

모든 새 파일의 상단에는 파일명, 목적, 기능, `change(add)-hyungchul-20260503-2335` 주석을 넣었습니다. 이번 수정 위치에는 `change(add)-hyungchul-20260504-1425` 주석을 추가했습니다.

기존 업체 코드 파일을 직접 수정하지 않고, 별도 WinForms 프로젝트로 구성했습니다. 따라서 업체 제공 `LibFT4222-v1.4.8`과 `FT4222H_Test_Utility_v1.0.0.2`는 그대로 보존하고, 필요한 DLL만 `vendor_dlls`에 복사하는 방식으로 사용하면 됩니다.


## 2026-05-05 JPEG 저장 보정 수정

Viewer에서는 `FF D8` JPEG SOI marker를 찾아 보정한 Byte로 Decode했지만, 이전 버전은 저장 시 SPI 원본 Payload를 그대로 `.jpg`로 저장했습니다.
실제 로그에서 `First16=00 FF D8 ...`처럼 SOI 앞에 dummy byte가 1Byte 포함되고, 뒤쪽에도 `00` padding이 포함될 수 있어 Windows 사진 앱이나 업로드 검증기가 파일을 손상된 JPEG로 판단할 수 있습니다.

이번 수정에서는 `HimaxImageConverter.NormalizeJpegForFile()`을 추가하고, JPEG 저장 시에도 Viewer와 동일하게 `FF D8`부터 시작하고 가능하면 마지막 `FF D9`까지의 Byte만 저장합니다.

수정 주석: `change(add)-hyungchul-20260505-0135`
