using OpenCvSharp;
using OpenCvSharp.Dnn;

namespace Kerbagio.FaceId;

/// <summary>A detected face in frame coordinates.</summary>
public sealed record FaceDetection(Rect2f Box, Point2f[] Landmarks, float Score)
{
    /// <summary>Head roll in degrees, from the line between the eyes.</summary>
    public double RollDegrees =>
        Math.Atan2(Landmarks[1].Y - Landmarks[0].Y, Landmarks[1].X - Landmarks[0].X) * 180 / Math.PI;
}

public enum FaceQuality
{
    Good,
    NoFace,
    MultipleFaces,
    TooSmall,
    NotCentered,
    Tilted,
}

public sealed record FaceAnalysis(FaceDetection? Face, FaceQuality Quality, float[]? Embedding, int FaceCount)
{
    public string Hint => Quality switch
    {
        FaceQuality.Good => "Hold still…",
        FaceQuality.NoFace => "Look at the camera",
        FaceQuality.MultipleFaces => "Only one person in the frame, please",
        FaceQuality.TooSmall => "Move a little closer",
        FaceQuality.NotCentered => "Center your face in the frame",
        FaceQuality.Tilted => "Keep your head straight",
        _ => "",
    };
}

/// <summary>
/// Face detection (YuNet) and recognition (SFace) on OpenCV's DNN module.
/// Not thread-safe: use one instance per worker thread.
/// </summary>
public sealed class FaceEngine : IDisposable
{
    public const string DetectorFile = "face_detection_yunet_2023mar.onnx";
    public const string RecognizerFile = "face_recognition_sface_2021dec.onnx";

    private const int InputSize = 640;
    private static readonly int[] Strides = [8, 16, 32];
    private static readonly string[] OutputNames =
    [
        "cls_8", "cls_16", "cls_32",
        "obj_8", "obj_16", "obj_32",
        "bbox_8", "bbox_16", "bbox_32",
        "kps_8", "kps_16", "kps_32",
    ];

    private readonly Net _detector;
    private readonly Net _recognizer;

    public FaceEngine(string modelDirectory)
    {
        var det = Path.Combine(modelDirectory, DetectorFile);
        var rec = Path.Combine(modelDirectory, RecognizerFile);
        if (!File.Exists(det) || !File.Exists(rec))
        {
            throw new FileNotFoundException(
                $"Face ID models were not found in \"{modelDirectory}\". Build the solution once with internet access to download them.");
        }

        _detector = CvDnn.ReadNetFromOnnx(det) ?? throw new InvalidOperationException("Could not load the YuNet model.");
        _recognizer = CvDnn.ReadNetFromOnnx(rec) ?? throw new InvalidOperationException("Could not load the SFace model.");
    }

    /// <summary>Models next to the running app (copied there by the build).</summary>
    public static string DefaultModelDirectory => Path.Combine(AppContext.BaseDirectory, "models");

    public static bool ModelsAvailable(string? directory = null)
    {
        directory ??= DefaultModelDirectory;
        return File.Exists(Path.Combine(directory, DetectorFile)) && File.Exists(Path.Combine(directory, RecognizerFile));
    }

    public float ScoreThreshold { get; set; } = 0.85f;
    public float NmsThreshold { get; set; } = 0.3f;

    /// <summary>Detects faces, checks the main face is usable, and computes its embedding.</summary>
    public FaceAnalysis Analyze(Mat bgrFrame, bool computeEmbedding = true)
    {
        ArgumentNullException.ThrowIfNull(bgrFrame);
        var faces = Detect(bgrFrame);
        if (faces.Count == 0)
        {
            return new FaceAnalysis(null, FaceQuality.NoFace, null, 0);
        }

        var main = faces.MaxBy(f => f.Box.Width * f.Box.Height)!;
        var quality = CheckQuality(main, faces, bgrFrame.Width, bgrFrame.Height);
        float[]? embedding = null;
        if (quality == FaceQuality.Good && computeEmbedding)
        {
            embedding = Embed(bgrFrame, main);
        }

        return new FaceAnalysis(main, quality, embedding, faces.Count);
    }

    public IReadOnlyList<FaceDetection> Detect(Mat bgr)
    {
        ArgumentNullException.ThrowIfNull(bgr);
        if (bgr.Empty())
        {
            return [];
        }

        // Letterbox into a 640×640 input (top-left aligned) and remember the scale.
        var scale = InputSize / (float)Math.Max(bgr.Width, bgr.Height);
        using var resized = new Mat();
        Cv2.Resize(bgr, resized, new Size((int)Math.Round(bgr.Width * scale), (int)Math.Round(bgr.Height * scale)));
        using var padded = new Mat();
        Cv2.CopyMakeBorder(resized, padded, 0, InputSize - resized.Height, 0, InputSize - resized.Width,
            BorderTypes.Constant, Scalar.All(0));

        using var blob = CvDnn.BlobFromImage(padded, 1.0, new Size(InputSize, InputSize), new Scalar(0, 0, 0), swapRB: false, crop: false);
        _detector.SetInput(blob);
        var outputs = OutputNames.Select(_ => new Mat()).ToArray();
        try
        {
            _detector.Forward(outputs, OutputNames);
            return Decode(outputs, scale);
        }
        finally
        {
            foreach (var m in outputs)
            {
                m.Dispose();
            }
        }
    }

    /// <summary>128-number SFace embedding of an aligned face, L2-normalized.</summary>
    public float[] Embed(Mat bgr, FaceDetection face)
    {
        ArgumentNullException.ThrowIfNull(bgr);
        ArgumentNullException.ThrowIfNull(face);
        using var aligned = AlignCrop(bgr, face);
        using var blob = CvDnn.BlobFromImage(aligned, 1.0, new Size(FaceAlignment.SFaceSize, FaceAlignment.SFaceSize),
            new Scalar(0, 0, 0), swapRB: true, crop: false);
        _recognizer.SetInput(blob);
        using var output = _recognizer.Forward();
        var values = ReadFloats(output);
        var norm = Math.Sqrt(values.Sum(v => (double)v * v));
        return norm == 0 ? values : values.Select(v => (float)(v / norm)).ToArray();
    }

    public static Mat AlignCrop(Mat bgr, FaceDetection face)
    {
        ArgumentNullException.ThrowIfNull(bgr);
        ArgumentNullException.ThrowIfNull(face);
        var src = face.Landmarks.Select(p => (p.X, p.Y)).ToArray();
        var m = FaceAlignment.SimilarityTransform(src, FaceAlignment.SFaceReference);
        using var transform = new Mat(2, 3, MatType.CV_64FC1);
        for (var r = 0; r < 2; r++)
        {
            for (var c = 0; c < 3; c++)
            {
                transform.Set(r, c, m[r, c]);
            }
        }

        var aligned = new Mat();
        Cv2.WarpAffine(bgr, aligned, transform, new Size(FaceAlignment.SFaceSize, FaceAlignment.SFaceSize));
        return aligned;
    }

    private static FaceQuality CheckQuality(FaceDetection main, IReadOnlyList<FaceDetection> all, int width, int height)
    {
        var mainArea = main.Box.Width * main.Box.Height;
        // A second face at least half as big as the main one: someone else is in frame.
        if (all.Count(f => f.Box.Width * f.Box.Height >= mainArea * 0.5f) > 1)
        {
            return FaceQuality.MultipleFaces;
        }

        if (main.Box.Width < Math.Min(width, height) * 0.18f)
        {
            return FaceQuality.TooSmall;
        }

        var cx = main.Box.X + (main.Box.Width / 2);
        var cy = main.Box.Y + (main.Box.Height / 2);
        if (cx < width * 0.2f || cx > width * 0.8f || cy < height * 0.15f || cy > height * 0.85f ||
            main.Box.X < 0 || main.Box.Y < 0 || main.Box.X + main.Box.Width > width || main.Box.Y + main.Box.Height > height)
        {
            return FaceQuality.NotCentered;
        }

        return Math.Abs(main.RollDegrees) > 20 ? FaceQuality.Tilted : FaceQuality.Good;
    }

    // Port of cv::FaceDetectorYN's post-processing for the 2023mar YuNet model.
    private List<FaceDetection> Decode(Mat[] outputs, float scale)
    {
        var boxes = new List<Rect>();
        var scores = new List<float>();
        var candidates = new List<FaceDetection>();

        for (var s = 0; s < Strides.Length; s++)
        {
            var stride = Strides[s];
            var cols = InputSize / stride;
            var rows = InputSize / stride;
            var cls = ReadFloats(outputs[s]);
            var obj = ReadFloats(outputs[s + 3]);
            var bbox = ReadFloats(outputs[s + 6]);
            var kps = ReadFloats(outputs[s + 9]);

            for (var r = 0; r < rows; r++)
            {
                for (var c = 0; c < cols; c++)
                {
                    var idx = (r * cols) + c;
                    var score = MathF.Sqrt(Math.Clamp(cls[idx], 0f, 1f) * Math.Clamp(obj[idx], 0f, 1f));
                    if (score < ScoreThreshold)
                    {
                        continue;
                    }

                    var cx = (c + bbox[(idx * 4) + 0]) * stride;
                    var cy = (r + bbox[(idx * 4) + 1]) * stride;
                    var w = MathF.Exp(bbox[(idx * 4) + 2]) * stride;
                    var h = MathF.Exp(bbox[(idx * 4) + 3]) * stride;

                    var landmarks = new Point2f[5];
                    for (var n = 0; n < 5; n++)
                    {
                        landmarks[n] = new Point2f(
                            (kps[(idx * 10) + (2 * n)] + c) * stride / scale,
                            (kps[(idx * 10) + (2 * n) + 1] + r) * stride / scale);
                    }

                    var box = new Rect2f((cx - (w / 2)) / scale, (cy - (h / 2)) / scale, w / scale, h / scale);
                    candidates.Add(new FaceDetection(box, landmarks, score));
                    boxes.Add(new Rect((int)box.X, (int)box.Y, (int)box.Width, (int)box.Height));
                    scores.Add(score);
                }
            }
        }

        if (candidates.Count == 0)
        {
            return candidates;
        }

        CvDnn.NMSBoxes(boxes, scores, ScoreThreshold, NmsThreshold, out var keep);
        return keep.Select(i => candidates[i]).ToList();
    }

    private static unsafe float[] ReadFloats(Mat m)
    {
        if (m.Type() != MatType.CV_32F && m.Type() != MatType.CV_32FC1)
        {
            throw new InvalidOperationException($"Unexpected network output type {m.Type()}.");
        }

        var count = checked((int)(m.Total() * m.Channels()));
        var result = new float[count];
        new ReadOnlySpan<float>((void*)m.DataPointer, count).CopyTo(result);
        return result;
    }

    public void Dispose()
    {
        _detector.Dispose();
        _recognizer.Dispose();
    }
}
