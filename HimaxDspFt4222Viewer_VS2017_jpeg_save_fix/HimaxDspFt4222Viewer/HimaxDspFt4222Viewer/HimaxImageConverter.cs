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
