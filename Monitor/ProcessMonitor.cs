using System;
using etw.Core;
using Microsoft.Diagnostics.Tracing.Parsers.Kernel;

namespace etw.Monitor
{
    public class ProcessMonitor
    {
        private readonly EtwWrapper _wrapper;

        public event Action<ProcessTraceData> OnProcessStarted;
        public event Action<ProcessTraceData> OnProcessStopped;

        public ProcessMonitor(EtwWrapper wrapper) => _wrapper = wrapper;

        public void Subscribe()
        {
            if (_wrapper.KernelParser != null)
            {
                _wrapper.KernelParser.ProcessStart += HandleStart;
                _wrapper.KernelParser.ProcessStop += HandleStop;
            }
        }

        public void Unsubscribe()
        {
            if (_wrapper.KernelParser != null)
            {
                _wrapper.KernelParser.ProcessStart -= HandleStart;
                _wrapper.KernelParser.ProcessStop -= HandleStop;
            }
        }

        private void HandleStart(ProcessTraceData data)
            => OnProcessStarted?.Invoke(data);

        private void HandleStop(ProcessTraceData data)
            => OnProcessStopped?.Invoke(data);
    }
}