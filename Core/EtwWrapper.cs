using System;
using System.Threading;
using Microsoft.Diagnostics.Tracing;
using Microsoft.Diagnostics.Tracing.Parsers;
using Microsoft.Diagnostics.Tracing.Session;

namespace etw.Core
{
    public class EtwWrapper : IDisposable
    {
        private TraceEventSession _kernelSession;
        private TraceEventSession _auditSession;
        private readonly string _auditSessionName = "ETWSession";
        private bool _isStarted = false;
        private readonly object _lock = new object();

        public KernelTraceEventParser KernelParser => _kernelSession?.Source.Kernel;
        public ETWTraceEventSource AuditSource => _auditSession?.Source;

        public void Start()
        {
            lock (_lock)
            {
                if (_isStarted) return;

                try
                {
                    TraceEventSession.GetActiveSession(KernelTraceEventParser.KernelSessionName)?.Stop(true);
                    TraceEventSession.GetActiveSession(_auditSessionName)?.Stop(true);

                    _kernelSession = new TraceEventSession(KernelTraceEventParser.KernelSessionName);
                    _kernelSession.EnableKernelProvider(
                        KernelTraceEventParser.Keywords.Process |
                        KernelTraceEventParser.Keywords.ImageLoad |
                        KernelTraceEventParser.Keywords.NetworkTCPIP |
                        KernelTraceEventParser.Keywords.Registry |
                        KernelTraceEventParser.Keywords.Thread |
                        KernelTraceEventParser.Keywords.FileIO |
                        KernelTraceEventParser.Keywords.FileIOInit
                    );

                    _auditSession = new TraceEventSession(_auditSessionName);
                    _auditSession.EnableProvider("Microsoft-Windows-Kernel-Audit-API-Calls");

                    new Thread(() => { try { _kernelSession.Source.Process(); } catch { } }) { IsBackground = true }.Start();
                    new Thread(() => { try { _auditSession.Source.Process(); } catch { } }) { IsBackground = true }.Start();

                    Thread.Sleep(100);

                    _isStarted = true;
                    Console.WriteLine("[CORE] Hammasiga obuna bo'lindi");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[CORE ERROR] {ex.Message}");
                    Stop();
                }
            }
        }

        public void Stop()
        {
            lock (_lock)
            {
                _kernelSession?.Dispose();
                _auditSession?.Dispose();
                _kernelSession = null;
                _auditSession = null;
                _isStarted = false;
            }
        }

        public void Dispose() => Stop();
    }
}