using System;
using etw.Core;
using Microsoft.Diagnostics.Tracing.Parsers.Kernel;

namespace etw.Monitor
{
    public class NetworkMonitor
    {
        private readonly EtwWrapper _wrapper;

        public event Action<string, string, string, int> OnNetworkActivity;

        public NetworkMonitor(EtwWrapper wrapper) => _wrapper = wrapper;

        public void Subscribe()
        {
            if (_wrapper.KernelParser != null)
                _wrapper.KernelParser.TcpIpConnect += HandleTcpConnect;
        }

        public void Unsubscribe()
        {
            if (_wrapper.KernelParser != null)
                _wrapper.KernelParser.TcpIpConnect -= HandleTcpConnect;
        }

        private void HandleTcpConnect(TcpIpConnectTraceData data)
        {
            try
            {
                var props = data.GetType().GetProperties();
                object destIp = null;
                object srcIp = null;

                foreach (var p in props)
                {
                    if (p.Name.ToLower() == "daddr") destIp = p.GetValue(data, null);
                    if (p.Name.ToLower() == "saddr") srcIp = p.GetValue(data, null);
                }

                string procName = data.ProcessName;
                int port = data.dport;

                if (destIp != null)
                {
                    OnNetworkActivity?.Invoke(procName, srcIp?.ToString(), destIp.ToString(), port);
                }
            }
            catch { }
        }
    }
}