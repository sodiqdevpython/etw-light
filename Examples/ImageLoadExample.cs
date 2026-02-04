using System;
using etw.Core;
using etw.Monitor;

namespace etw.Examples
{
    public static class ImageLoadExample
    {
        public static void Run(EtwWrapper core)
        {
            var monitor = new ImageLoadMonitor(core);

            monitor.OnImageLoaded += (data) =>
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write($"[IMAGE] ");
                Console.ForegroundColor = ConsoleColor.Gray;

                Console.WriteLine($"{data.ProcessName} yukladi: {data.FileName}");

                Console.ResetColor();
            };

            monitor.Subscribe();
        }
    }
}