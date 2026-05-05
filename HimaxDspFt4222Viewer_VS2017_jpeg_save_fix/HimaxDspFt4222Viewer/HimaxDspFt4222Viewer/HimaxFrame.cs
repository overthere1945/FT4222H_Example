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
