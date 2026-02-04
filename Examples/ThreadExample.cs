using System;
using etw.Core;
using etw.Monitor;

namespace etw.Examples
{
    public static class ThreadExample
    {
        public static void Run(EtwWrapper core)
        {
            var monitor = new ThreadMonitor(core);

            monitor.OnThreadStarted += (data) =>
            {
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.Write($"[Thread start] ");
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.WriteLine($"PID: {data.ProcessID.ToString()} | TID: {data.ThreadID}");
                Console.ResetColor();
            };

            monitor.OnThreadStopped += (data) =>
            {
                Console.ForegroundColor = ConsoleColor.DarkCyan;
                Console.Write($"[Thread stop] ");
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine($"PID: {data.ProcessID.ToString()} | TID: {data.ThreadID}");
                Console.ResetColor();
            };

            monitor.Subscribe();
        }
    }
}