using System;
using etw.Core;
using Microsoft.Diagnostics.Tracing;

namespace etw.Monitor
{
    public class ApiCallMonitor
    {
        private readonly EtwWrapper _wrapper;
        public event Action<int, int, ulong, string> OnCriticalAccess;

        const ulong CREATE_THREAD = 0x0002;
        const ulong VM_WRITE = 0x0020;
        const ulong VM_OPERATION = 0x0008;
        const ulong VM_READ = 0x0010;
        const ulong DUP_HANDLE = 0x0040;

        public ApiCallMonitor(EtwWrapper wrapper) => _wrapper = wrapper;

        public void Subscribe()
        {
            if (_wrapper.AuditSource != null)
                _wrapper.AuditSource.Dynamic.All += HandleEvent;
        }

        private void HandleEvent(TraceEvent e)
        {
            if (e.ProviderName != "Microsoft-Windows-Kernel-Audit-API-Calls") return;

            var targetObj = e.PayloadByName("TargetProcessId");
            var accessObj = e.PayloadByName("DesiredAccess");

            if (targetObj == null || accessObj == null) return;

            int attacker = e.ProcessID;
            int target = Convert.ToInt32(targetObj);
            ulong access = Convert.ToUInt64(accessObj);

            if (attacker <= 0 || target <= 0 || attacker == target) return;
            if ((access & (VM_WRITE | CREATE_THREAD)) == 0) return;

            string names = DecodeAccess(access);
            OnCriticalAccess?.Invoke(attacker, target, access, names);
        }

        private string DecodeAccess(ulong a)
        {
            string s = "";
            if ((a & CREATE_THREAD) != 0) s += "CREATE_THREAD ";
            if ((a & VM_OPERATION) != 0) s += "VM_OPERATION ";
            if ((a & VM_READ) != 0) s += "VM_READ ";
            if ((a & VM_WRITE) != 0) s += "VM_WRITE ";
            if ((a & DUP_HANDLE) != 0) s += "DUP_HANDLE ";
            return string.IsNullOrEmpty(s) ? "OTHER" : s.Trim();
        }
    }
}