using System;
using etw.Core;
using Microsoft.Diagnostics.Tracing.Parsers.Kernel;

namespace etw.Monitor
{
    public class ThreadMonitor
    {
        private readonly EtwWrapper _wrapper;

        public event Action<ThreadTraceData> OnThreadStarted;
        public event Action<ThreadTraceData> OnThreadStopped;

        public ThreadMonitor(EtwWrapper wrapper) => _wrapper = wrapper;

        public void Subscribe()
        {
            if (_wrapper.KernelParser != null)
            {
                _wrapper.KernelParser.ThreadStart += HandleThreadStart;
                _wrapper.KernelParser.ThreadStop += HandleThreadStop;
            }
        }

        public void Unsubscribe()
        {
            if (_wrapper.KernelParser != null)
            {
                _wrapper.KernelParser.ThreadStart -= HandleThreadStart;
                _wrapper.KernelParser.ThreadStop -= HandleThreadStop;
            }
        }

        private void HandleThreadStart(ThreadTraceData data)
        {
            OnThreadStarted?.Invoke(data);
        }

        private void HandleThreadStop(ThreadTraceData data)
        {
            OnThreadStopped?.Invoke(data);
        }
    }
}