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
