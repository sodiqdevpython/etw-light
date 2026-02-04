using System;
using etw.Core;
using etw.Monitor;

namespace etw.Examples
{
    public static class FileExample
    {
        public static void Run(EtwWrapper core)
        {
            var monitor = new FileMonitor(core);

            monitor.OnFileActivity += (proc, action, path) =>
            {
                if (!string.IsNullOrEmpty(path))
                {

                    Console.WriteLine($"[FILE] {proc} | {action} | {path}");
                    Console.ResetColor();
                }
            };

            monitor.Subscribe();
            Console.WriteLine("FileMonitor ishladi...");
        }
    }
}