using FFmpeg.AutoGen;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ffmpeg
{
    public sealed class OutputExecuter
    {
        private readonly IList<IOutput> _outputs = new List<IOutput>();
        public OutputExecuter() {
            _outputs.Add(new SaveImageOutput());
        }
        public void Send(AVFrame frame)
        {
            foreach (var output in _outputs)
            {
                output.Receive(frame);
            }
        }

    }
    public interface IOutput
    {
        void Receive(AVFrame frame);
    }
    internal class SaveImageOutput: IOutput
    {
        private DateTime _captureTime = DateTime.Now;

        public void Receive(AVFrame frame)
        {
            if (DateTime.Now < _captureTime.AddSeconds(10)) return;
            _captureTime = DateTime.Now;

        }
    }
}
