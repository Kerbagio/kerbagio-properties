using OpenCvSharp;

namespace Kerbagio.FaceId;

/// <summary>
/// Reads webcam frames on a background thread. v1 grabbed a single frame on the UI thread,
/// and the first frame of a webcam is often black while the sensor adjusts its exposure.
/// </summary>
public sealed class CameraSource : IDisposable
{
    private readonly int _cameraIndex;
    private CancellationTokenSource? _cts;
    private Task? _loop;

    public CameraSource(int cameraIndex = 0) => _cameraIndex = cameraIndex;

    /// <summary>Called on the camera thread for every frame. The Mat is disposed after the handler returns.</summary>
    public event Action<Mat>? FrameArrived;

    /// <summary>Called once if the camera can't be opened or stops delivering frames.</summary>
    public event Action<string>? Failed;

    public bool IsRunning => _loop is { IsCompleted: false };

    public void Start()
    {
        if (IsRunning)
        {
            return;
        }

        _cts = new CancellationTokenSource();
        var token = _cts.Token;
        _loop = Task.Factory.StartNew(() => Run(token), token, TaskCreationOptions.LongRunning, TaskScheduler.Default);
    }

    public void Stop()
    {
        _cts?.Cancel();
        try
        {
            _loop?.Wait(TimeSpan.FromSeconds(3));
        }
        catch (AggregateException)
        {
            // The loop reports its own failures through Failed.
        }

        _cts?.Dispose();
        _cts = null;
        _loop = null;
    }

    private void Run(CancellationToken token)
    {
        // DirectShow opens much faster than the default Media Foundation backend on Windows.
        using var capture = new VideoCapture(_cameraIndex, VideoCaptureAPIs.DSHOW);
        if (!capture.IsOpened())
        {
            Failed?.Invoke("No camera was found, or another app is using it.");
            return;
        }

        capture.Set(VideoCaptureProperties.FrameWidth, 640);
        capture.Set(VideoCaptureProperties.FrameHeight, 480);

        var emptyFrames = 0;
        using var frame = new Mat();
        while (!token.IsCancellationRequested)
        {
            if (!capture.Read(frame) || frame.Empty())
            {
                if (++emptyFrames > 50)
                {
                    Failed?.Invoke("The camera stopped sending images.");
                    return;
                }

                Thread.Sleep(20);
                continue;
            }

            emptyFrames = 0;
            Cv2.Flip(frame, frame, FlipMode.Y); // mirror, like a selfie camera
            FrameArrived?.Invoke(frame);
        }
    }

    public void Dispose() => Stop();
}
