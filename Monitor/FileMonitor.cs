using System;
using etw.Core;
using Microsoft.Diagnostics.Tracing.Parsers.Kernel;

namespace etw.Monitor
{
    public class FileMonitor
    {
        private readonly EtwWrapper _wrapper;
        public event Action<string, string, string> OnFileActivity;

        public FileMonitor(EtwWrapper wrapper) => _wrapper = wrapper;

        public void Subscribe()
        {
            if (_wrapper.KernelParser != null)
            {
                _wrapper.KernelParser.FileIOCreate += HandleCreate;
                _wrapper.KernelParser.FileIOWrite += HandleWrite;

                _wrapper.KernelParser.FileIODelete += HandleDelete;
                _wrapper.KernelParser.FileIORename += HandleRename;
            }
        }

        private void HandleCreate(FileIOCreateTraceData data)
            => OnFileActivity?.Invoke(data.ProcessName, "CREATE", data.FileName);

        private void HandleWrite(FileIOReadWriteTraceData data)
            => OnFileActivity?.Invoke(data.ProcessName, "WRITE", data.FileName);

        private void HandleDelete(FileIOInfoTraceData data)
            => OnFileActivity?.Invoke(data.ProcessName, "DELETE", data.FileName);

        private void HandleRename(FileIOInfoTraceData data)
            => OnFileActivity?.Invoke(data.ProcessName, "RENAME", data.FileName);

        public void Unsubscribe()
        {
            if (_wrapper.KernelParser != null)
            {
                _wrapper.KernelParser.FileIOCreate -= HandleCreate;
                _wrapper.KernelParser.FileIOWrite -= HandleWrite;
                _wrapper.KernelParser.FileIODelete -= HandleDelete;
                _wrapper.KernelParser.FileIORename -= HandleRename;
            }
        }
    }
}