using System;
using etw.Core;
using etw.Monitor;

namespace etw.Examples
{
    public static class NetworkExample
    {
        public static void Run(EtwWrapper core)
        {
            var monitor = new NetworkMonitor(core);

            monitor.OnNetworkActivity += (proc, src, dest, port) =>
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"[NET] {proc.PadRight(15)} | {src} => {dest}:{port}");
                Console.ResetColor();
            };

            monitor.Subscribe();
        }
    }
}