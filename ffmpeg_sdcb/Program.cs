using Sdcb.FFmpeg.Codecs;
using Sdcb.FFmpeg.Formats;
using Sdcb.FFmpeg.Raw;
using Sdcb.FFmpeg.Swscales;
using Sdcb.FFmpeg.Toolboxs.Extensions;
using Sdcb.FFmpeg.Utils;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Unicode;

namespace ffmpeg_sdcb
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }

    internal class FFmpegSample
    {
        internal void ReadLocalCamera()
        {

        }

        internal void ReadRtspServer()
        {
            DateTime startTime = DateTime.Now;
            CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
            cancellationTokenSource.CancelAfter(TimeSpan.FromMinutes(3));
            string url = "";
            MediaDictionary options = new MediaDictionary();

            using FormatContext inContext = FormatContext.OpenInputUrl(url, options: options);
            inContext.LoadStreamInfo();
            MediaStream inAudioStream = inContext.GetAudioStream();
            MediaStream inVideoStream = inContext.GetVideoStream();

            using FormatContext outContext = FormatContext.AllocOutput(formatName: "mp4");

            using FormatContext outContext = FormatContext.AllocOutput(formatName: "mp4");
            using IOContext io = IOContext.OpenWrite(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, $"output.mp4"));
            outContext.Pb = io;

            MediaStream outVideoStream = outContext.NewStream(Codec.FindEncoderById(inVideoStream.Codecpar!.CodecId));
            outVideoStream.Codecpar!.CopyFrom(inVideoStream.Codecpar);
            outVideoStream.TimeBase = inVideoStream.RFrameRate.Inverse();
            outVideoStream.SampleAspectRatio = inVideoStream.SampleAspectRatio;

            MediaStream outAudioStream = outContext.NewStream(Codec.FindEncoderById(inAudioStream.Codecpar!.CodecId));
            outAudioStream.Codecpar!.CopyFrom(inAudioStream.Codecpar);
            outAudioStream.TimeBase = inAudioStream.TimeBase;
            //outAudioStream.Codecpar.ChLayout = (ulong)ffmpeg.av_channel_layout_default((ulong)inAudioStream.Codecpar.ChLayout, 0);

            outContext.WriteHeader();

            foreach (var packet in inContext.ReadPackets())
            {
                if (cancellationTokenSource.IsCancellationRequested) break;

                if (packet.StreamIndex == inAudioStream.Index)
                {
                    using var packetNew = packet.Clone();
                    packetNew.RescaleTimestamp(inAudioStream.TimeBase, outAudioStream.TimeBase);
                    outContext.WritePacket(packetNew);
                    packetNew.Unref();
                }
                else if (packet.StreamIndex == inVideoStream.Index)
                {
                    using var packetNew = packet.Clone();
                    packetNew.RescaleTimestamp(inVideoStream.TimeBase, outVideoStream.TimeBase);
                    outContext.WritePacket(packetNew);
                    packetNew.Unref();

                    if(DateTime.Now.Subtract(startTime).TotalSeconds/10 == 0)
                    {
                        using var packetNe2 = packet.Clone();
                        using var decoder = new CodecContext(inContext.VideoCodec);
                        foreach (var frame in new[] { packetNe2 }.DecodePackets(decoder))
                        {
                            if(frame.Format != (int)AVPixelFormat.Rgb24)
                            {
                                using VideoFrameConverter sws = new();
                                using Frame dest = Frame.CreateVideo(inVideoStream.Codecpar.Width, inVideoStream.Codecpar.Height, AVPixelFormat.Rgb24);
                                sws.ConvertFrame(frame, dest);
                                using var imageFc = FormatContext.AllocOutput(formatName: "jpg");
                                var bytes = dest.EncodeToBytes(imageFc.OutputFormat);
                            }
                            else
                            {
                                
                            }
                            
                        }
                    }

                }
                packet.Unref();
                packet.Dispose();
            }

            outContext.WriteTrailer();
        }
    }

    internal static class AvFrameExtensions
    {
        internal static Bitmap ConvertToBitmap(this Frame frame)
        {
            IntPtr ptr = Marshal.UnsafeAddrOfPinnedArrayElement(frame.ToImageBuffer(), 0);
            Bitmap bitmap = new Bitmap(frame.Width, frame.Height, frame.Width * 3,
                       System.Drawing.Imaging.PixelFormat.Format24bppRgb, ptr);
            return bitmap;
        } 
    }
}
