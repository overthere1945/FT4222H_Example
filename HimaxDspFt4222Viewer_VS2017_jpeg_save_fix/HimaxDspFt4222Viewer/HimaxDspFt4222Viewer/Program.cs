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
