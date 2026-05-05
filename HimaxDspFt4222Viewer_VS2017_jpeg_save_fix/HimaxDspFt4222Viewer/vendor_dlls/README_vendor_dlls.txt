이 폴더에 실행에 필요한 FTDI x64 DLL을 넣으세요.

필수 DLL:
1. ftd2xx.dll
2. LibFT4222-64.dll

Visual Studio에서 빌드하면 HimaxDspFt4222Viewer.csproj의 AfterBuild Target이 이 폴더의 *.dll 파일을 bin\x64\Debug 또는 bin\x64\Release 출력 폴더로 복사합니다.

주의:
- 이 ZIP에는 FTDI 업체 DLL을 포함하지 않았습니다.
- 업체 제공 LibFT4222-v1.4.8 패키지 또는 FT4222H_Test_Utility_v1.0.0.2 실행 폴더에서 위 DLL을 복사해 주세요.
