using FFmpeg.AutoGen;
using FFmpeg.AutoGen.Extensions1;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;

namespace ffmpeg
{
    internal class Program
    {
        static void Main(string[] args)
        {
            FFmpegBinariesHelper.RegisterFFmpegBinaries();
            DynamicallyLoadedBindings.Initialize();

            FFmpegHelper.SetupLogging();
            FFmpegHelper.ConfigureHWDecoder(out var deviceType);

            Directory.CreateDirectory("frames");

            Console.WriteLine("Decoding...");

            var opt = new Dictionary<string, string>() {
                { "video_size", "1920*1080" },
                //{ "rtbufsize", "512M"},
                { "framerate", "20"},
                //{ "vcodec", "mjpeg"},
            };
            using VideoStreamDecoder vsd = new VideoStreamDecoder("video=Microsoft Camera Rear", "dshow", opt, deviceType);
            Console.WriteLine($"codec name: {vsd.CodecName}");

            var info = vsd.GetContextInfo();
            info.ToList().ForEach(x => Console.WriteLine($"{x.Key} = {x.Value}"));
            var sourceSize = vsd.FrameSize;
            var sourcePixelFormat = deviceType == AVHWDeviceType.AV_HWDEVICE_TYPE_NONE
                ? vsd.PixelFormat
                : FFmpegHelper.GetHWPixelFormat(deviceType);
            var destinationSize = sourceSize;
            var destinationPixelFormat = AVPixelFormat.AV_PIX_FMT_BGR24;
            using var vfc = new VideoFrameConverter(sourceSize, sourcePixelFormat, destinationSize, destinationPixelFormat);

            var frameNumber = 0;

            while (vsd.TryDecodeNextFrame(out var frame))
            {
                var convertedFrame = vfc.Convert(frame);

                using (var bitmap = new Bitmap(convertedFrame.width,
                           convertedFrame.height,
                           convertedFrame.linesize[0],
                           PixelFormat.Format24bppRgb,
                           (IntPtr)convertedFrame.data[0]))
                    bitmap.Save($"frames/frame.{frameNumber:D8}.jpg", ImageFormat.Jpeg);

                Console.WriteLine($"frame: {frameNumber}");
                frameNumber++;
            }

            Console.WriteLine("Hello, World!");
        }
    }



}


