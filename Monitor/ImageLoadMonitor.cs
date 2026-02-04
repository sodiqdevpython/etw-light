using System;
using etw.Core;
using Microsoft.Diagnostics.Tracing.Parsers.Kernel;

namespace etw.Monitor
{
    public class ImageLoadMonitor
    {
        private readonly EtwWrapper _wrapper;

        public event Action<ImageLoadTraceData> OnImageLoaded;

        public ImageLoadMonitor(EtwWrapper wrapper) => _wrapper = wrapper;

        public void Subscribe()
        {
            if (_wrapper.KernelParser != null)
            {
                _wrapper.KernelParser.ImageLoad += HandleImageLoad;
            }
        }

        public void Unsubscribe()
        {
            if (_wrapper.KernelParser != null)
            {
                _wrapper.KernelParser.ImageLoad -= HandleImageLoad;
            }
        }

        private void HandleImageLoad(ImageLoadTraceData data)
        {
            OnImageLoaded?.Invoke(data);
        }
    }
}