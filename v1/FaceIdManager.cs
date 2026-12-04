using OpenCvSharp;

using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;

namespace AnthonyKerbageProject
{
    public static class FaceIdManager
    {
        
            private static readonly string FaceDataPath = "FaceData";

            static FaceIdManager()
            {
                if (!Directory.Exists(FaceDataPath))
                    Directory.CreateDirectory(FaceDataPath);
            }

            public static string? CaptureAndSaveFace(string userId)
            {
                using var capture = new VideoCapture(0);
                if (!capture.IsOpened())
                {
                    MessageBox.Show("Camera not available.");
                    return null;
                }

                Mat frame = new Mat();
                capture.Read(frame);

                if (frame.Empty())
                {
                    MessageBox.Show("Failed to capture image.");
                    return null;
                }

                string filePath = Path.Combine(FaceDataPath, userId + ".jpg");
                frame.SaveImage(filePath);

                return filePath;
            }

            public static string? TryLoginWithFace()
            {
                using var capture = new VideoCapture(0);
                Mat frame = new Mat();
                capture.Read(frame);

                if (frame.Empty())
                {
                    MessageBox.Show("Failed to capture face.");
                    return null;
                }

                foreach (var file in Directory.GetFiles(FaceDataPath, "*.jpg"))
                {
                    Mat stored = Cv2.ImRead(file);
                    double diff = Cv2.Norm(frame, stored, NormTypes.L2);

                    if (diff < 100000) 
                    {
                        return Path.GetFileNameWithoutExtension(file);
                    }
                }

                return null;
            }
        
    }
}
