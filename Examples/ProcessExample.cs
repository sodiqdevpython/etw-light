using System;
using etw.Core;
using etw.Monitor;

namespace etw.Examples
{
    public static class ProcessExample
    {
        public static void Run(EtwWrapper core)
        {
            var monitor = new ProcessMonitor(core);

            monitor.OnProcessStarted += (data) => {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"[Process Start] {data.ProcessName} (PID: {data.ProcessID})");
                Console.ResetColor();
            };

            monitor.OnProcessStopped += (data) => {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"[Process Stop] {data.ProcessName} (PID: {data.ProcessID})");
                Console.ResetColor();
            };

            monitor.Subscribe();
        }
    }
}