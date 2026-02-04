using System;
using etw.Core;
using Microsoft.Diagnostics.Tracing.Parsers.Kernel;

namespace etw.Monitor
{
    public class RegistryMonitor
    {
        private readonly EtwWrapper _wrapper;

        public event Action<string, string, string, string> OnRegistryActivity;

        public RegistryMonitor(EtwWrapper wrapper) => _wrapper = wrapper;

        public void Subscribe()
        {
            if (_wrapper.KernelParser != null)
            {
                _wrapper.KernelParser.RegistryCreate += HandleRegistry;
                _wrapper.KernelParser.RegistrySetValue += HandleRegistry;
                _wrapper.KernelParser.RegistryDelete += HandleRegistry;
            }
        }

        private void HandleRegistry(RegistryTraceData data)
        {
            try
            {
                string procName = data.ProcessName;
                string action = data.OpcodeName;
                string key = data.KeyName;
                string value = data.ValueName ?? "";

                if (string.IsNullOrEmpty(key)) return;

                OnRegistryActivity?.Invoke(procName, action, key, value);
            }
            catch { }
        }

        public void Unsubscribe()
        {
            if (_wrapper.KernelParser != null)
            {
                _wrapper.KernelParser.RegistryCreate -= HandleRegistry;
                _wrapper.KernelParser.RegistrySetValue -= HandleRegistry;
                _wrapper.KernelParser.RegistryDelete -= HandleRegistry;
            }
        }
    }
}