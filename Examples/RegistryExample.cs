using System;
using etw.Core;
using etw.Monitor;

namespace etw.Examples
{
    public static class RegistryExample
    {
        public static void Run(EtwWrapper core)
        {
            var monitor = new RegistryMonitor(core);
            monitor.OnRegistryActivity += (proc, action, key, val) =>
            {
                if (action.Contains("SetValue")) Console.ForegroundColor = ConsoleColor.Green;
                else if (action.Contains("Delete")) Console.ForegroundColor = ConsoleColor.Red;
                else Console.ForegroundColor = ConsoleColor.Blue;

                Console.WriteLine($"[REG] {proc.PadRight(15)} | {action.PadRight(10)} | {key} | {val}");
                Console.ResetColor();
            };

            monitor.Subscribe();
        }
    }
}