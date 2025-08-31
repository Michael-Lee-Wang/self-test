using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace FFmpeg.AutoGen.Extensions1
{
    public enum AV_BUFFERSRC_FLAG
    {
        NO_CHECK_FORMAT = 1,
        PUSH = 4,
        KEEP_REF = 8,
    }

    internal static class FFmpegHelper
    {
        public static AVRational AV_TIME_BASE_Q
        {
            get
            {
                return new AVRational { num = 1, den = ffmpeg.AV_TIME_BASE };
            }
        }

        // 2022-03-15 - cdba98bb80 - lavc 59.24.100 - avcodec.h codec_par.h
        //   Update AVCodecContext for the new channel layout API: add ch_layout,
        //   deprecate channels/channel_layout
        public static unsafe int av_channel_layout_copy(/* AVChannelLayout *dst, AVChannelLayout* src */)
        {
            throw new NotImplementedException();
        }

        public static AVRational av_inv_q(AVRational ts)
        {
            return new AVRational { num = ts.den, den = ts.num };
        }

        internal static string av_ts2str(long ts)
        {
            if (ts == ffmpeg.AV_NOPTS_VALUE)
            {
                return "NOPTS";
            }
            else
            {
                return ts.ToString();
            }
        }

        public static unsafe double av_q2d(AVRational* ar)
        {
            return (ar->num / (double)ar->den);
        }

        public static unsafe string av_ts2timestr(long pts, in AVRational av)
        {
            fixed (AVRational* pav = &av)
            {
                return (av_q2d(pav) * pts).ToString();
            }
        }

        public static unsafe string av_ts2timestr(long pts, AVRational* av)
        {
            if (pts == 0)
            {
                return "NOPTS";
            }

            return (av_q2d(av) * pts).ToString("G6");
        }

        public static unsafe string av_err2str(int error)
        {
            return av_strerror(error);
        }

        public static unsafe string av_strerror(int error)
        {
            var bufferSize = 1024;
            var buffer = stackalloc byte[bufferSize];
            ffmpeg.av_strerror(error, buffer, (ulong)bufferSize);
            var message = Marshal.PtrToStringAnsi((IntPtr)buffer);
            return message ?? "";
        }

        public static int ThrowExceptionIfError(this int error)
        {
            if (error < 0) throw new ApplicationException(av_strerror(error));
            return error;
        }

        public static unsafe string AnsiToString(byte* ptr)
        {
            return Marshal.PtrToStringAnsi(new IntPtr(ptr)) ?? "";
        }

        // PGM File Viewer (browser-based)
        // ; https://smallpond.ca/jim/photomicrography/pgmViewer/index.html
        public static unsafe void pgm_save(byte* buf, int wrap, int xsize, int ysize, string filename)
        {
            using FileStream fs = new FileStream(filename, FileMode.Create);

            byte[] header = Encoding.ASCII.GetBytes($"P5\n{xsize} {ysize}\n255\n");
            fs.Write(header);

            // C# - byte * (바이트 포인터)를 FileStream으로 쓰는 방법
            // https://www.sysnet.pe.kr/2/0/12913
            for (int i = 0; i < ysize; i++)
            {
                byte* ptr = buf + (i * wrap);
                ReadOnlySpan<byte> pos = new Span<byte>(ptr, xsize);

                fs.Write(pos);
            }
        }

        public static void PrintHwDevices()
        {
            AVHWDeviceType type = AVHWDeviceType.AV_HWDEVICE_TYPE_NONE;

            while ((type = ffmpeg.av_hwdevice_iterate_types(type)) != AVHWDeviceType.AV_HWDEVICE_TYPE_NONE)
            {
                Console.WriteLine($"{ffmpeg.av_hwdevice_get_type_name(type)}");
            }
        }

        public static unsafe void PrintCodecs()
        {
            const int AV_CODEC_HW_CONFIG_METHOD_HW_DEVICE_CTX = 0x01;

            void* iter = null;

            for (; ; )
            {
                AVCodec* cur = ffmpeg.av_codec_iterate(&iter);
                if (cur == null)
                {
                    break;
                }

                Console.WriteLine($"{FFmpegHelper.AnsiToString(cur->name)}({FFmpegHelper.AnsiToString(cur->long_name)})");

                AVCodecHWConfig* config = null;
                for (int n = 0; (config = ffmpeg.avcodec_get_hw_config(cur, n)) != null; n++)
                {

                    if ((config->methods & AV_CODEC_HW_CONFIG_METHOD_HW_DEVICE_CTX) == AV_CODEC_HW_CONFIG_METHOD_HW_DEVICE_CTX)
                    {
                        Console.WriteLine($"\thw-accel: {config->pix_fmt}, type: {config->device_type}, decoder: {ffmpeg.av_codec_is_decoder(cur)}, encoder: {ffmpeg.av_codec_is_encoder(cur)}");
                    }
                }
            }
        }

        public static int get_format_from_sample_fmt(out string fmt, AVSampleFormat sample_fmt)
        {
            fmt = "";

            foreach (var item in sample_fmt_entry.entries)
            {
                if (item.sample_fmt == sample_fmt)
                {
                    fmt = (BitConverter.IsLittleEndian) ? item.fmt_le : item.fmt_be;
                    return 0;
                }
            }

            return ffmpeg.AVERROR(ffmpeg.EINVAL);
        }

        public class sample_fmt_entry
        {
            public AVSampleFormat sample_fmt;
            public string fmt_be = "";
            public string fmt_le = "";

            public static sample_fmt_entry[] entries = new sample_fmt_entry[]
            {
            new sample_fmt_entry { sample_fmt = AVSampleFormat.AV_SAMPLE_FMT_U8, fmt_be = "u8", fmt_le = "u8" },
            new sample_fmt_entry { sample_fmt = AVSampleFormat.AV_SAMPLE_FMT_S16, fmt_be = "s16be", fmt_le = "s16le" },
            new sample_fmt_entry { sample_fmt = AVSampleFormat.AV_SAMPLE_FMT_S32, fmt_be = "s32be", fmt_le = "s32le" },
            new sample_fmt_entry { sample_fmt = AVSampleFormat.AV_SAMPLE_FMT_FLT, fmt_be = "f32be", fmt_le = "f32le" },
            new sample_fmt_entry { sample_fmt = AVSampleFormat.AV_SAMPLE_FMT_DBL, fmt_be = "f64be", fmt_le = "f64le" },
            };
        }




        public static void ConfigureHWDecoder(out AVHWDeviceType HWtype)
        {
            HWtype = AVHWDeviceType.AV_HWDEVICE_TYPE_NONE;
            Console.WriteLine("Use hardware acceleration for decoding?[n]");
            var key = Console.ReadLine();
            var availableHWDecoders = new Dictionary<int, AVHWDeviceType>();

            if (key == "y")
            {
                Console.WriteLine("Select hardware decoder:");
                var type = AVHWDeviceType.AV_HWDEVICE_TYPE_NONE;
                var number = 0;

                while ((type = ffmpeg.av_hwdevice_iterate_types(type)) != AVHWDeviceType.AV_HWDEVICE_TYPE_NONE)
                {
                    Console.WriteLine($"{++number}. {type}");
                    availableHWDecoders.Add(number, type);
                }

                if (availableHWDecoders.Count == 0)
                {
                    Console.WriteLine("Your system have no hardware decoders.");
                    HWtype = AVHWDeviceType.AV_HWDEVICE_TYPE_NONE;
                    return;
                }

                var decoderNumber = availableHWDecoders
                    .SingleOrDefault(t => t.Value == AVHWDeviceType.AV_HWDEVICE_TYPE_DXVA2).Key;
                if (decoderNumber == 0)
                    decoderNumber = availableHWDecoders.First().Key;
                Console.WriteLine($"Selected [{decoderNumber}]");
                int.TryParse(Console.ReadLine(), out var inputDecoderNumber);
                availableHWDecoders.TryGetValue(inputDecoderNumber == 0 ? decoderNumber : inputDecoderNumber,
                    out HWtype);
            }
        }

        public static AVPixelFormat GetHWPixelFormat(AVHWDeviceType hWDevice)
        {
            return hWDevice switch
            {
                AVHWDeviceType.AV_HWDEVICE_TYPE_NONE => AVPixelFormat.AV_PIX_FMT_NONE,
                AVHWDeviceType.AV_HWDEVICE_TYPE_VDPAU => AVPixelFormat.AV_PIX_FMT_VDPAU,
                AVHWDeviceType.AV_HWDEVICE_TYPE_CUDA => AVPixelFormat.AV_PIX_FMT_CUDA,
                AVHWDeviceType.AV_HWDEVICE_TYPE_VAAPI => AVPixelFormat.AV_PIX_FMT_VAAPI,
                AVHWDeviceType.AV_HWDEVICE_TYPE_DXVA2 => AVPixelFormat.AV_PIX_FMT_NV12,
                AVHWDeviceType.AV_HWDEVICE_TYPE_QSV => AVPixelFormat.AV_PIX_FMT_QSV,
                AVHWDeviceType.AV_HWDEVICE_TYPE_VIDEOTOOLBOX => AVPixelFormat.AV_PIX_FMT_VIDEOTOOLBOX,
                AVHWDeviceType.AV_HWDEVICE_TYPE_D3D11VA => AVPixelFormat.AV_PIX_FMT_NV12,
                AVHWDeviceType.AV_HWDEVICE_TYPE_DRM => AVPixelFormat.AV_PIX_FMT_DRM_PRIME,
                AVHWDeviceType.AV_HWDEVICE_TYPE_OPENCL => AVPixelFormat.AV_PIX_FMT_OPENCL,
                AVHWDeviceType.AV_HWDEVICE_TYPE_MEDIACODEC => AVPixelFormat.AV_PIX_FMT_MEDIACODEC,
                _ => AVPixelFormat.AV_PIX_FMT_NONE
            };
        }


        public static unsafe void SetupLogging()
        {
            ffmpeg.av_log_set_level(ffmpeg.AV_LOG_VERBOSE);

            // do not convert to local function
            av_log_set_callback_callback logCallback = (p0, level, format, vl) =>
            {
                if (level > ffmpeg.av_log_get_level()) return;

                var lineSize = 1024;
                var lineBuffer = stackalloc byte[lineSize];
                var printPrefix = 1;
                ffmpeg.av_log_format_line(p0, level, format, vl, lineBuffer, lineSize, &printPrefix);
                var line = Marshal.PtrToStringAnsi((IntPtr)lineBuffer);
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write(line);
                Console.ResetColor();
            };

            ffmpeg.av_log_set_callback(logCallback);
        }
        public static unsafe void ShowDshowDeviceOption()
        {
            AVFormatContext* pFormatCtx = ffmpeg.avformat_alloc_context();
            AVDictionary* options = null;
            ffmpeg.av_dict_set(&options, "list_options", "true", 0);
            AVInputFormat* iformat = ffmpeg.av_find_input_format("dshow");
            Console.WriteLine("========Device Option Info======");
            ffmpeg.avformat_open_input(&pFormatCtx, "video=Integrated Camera", iformat, &options);
            Console.WriteLine("================================");
        }

        public static unsafe void OpenDevice()
        {
            // 打开设备
            AVDictionary* format_opts = null;
            ffmpeg.av_dict_set(&format_opts, "video_size", "1920*1080", 0);
            ffmpeg.av_dict_set(&format_opts, "rtbufsize", "512M", 0);
            ffmpeg.av_dict_set(&format_opts, "framerate", "20", 0);
            //ffmpeg.av_dict_set(&format_opts, "vcodec", "mjpeg", 0);

            AVFormatContext* m_pFormatContent = ffmpeg.avformat_alloc_context();
            AVInputFormat* ifmt = ffmpeg.av_find_input_format("dshow");
           var result =  ffmpeg.avformat_open_input(&m_pFormatContent, "video=Microsoft Camera Rear", ifmt, &format_opts);
    
    }
}