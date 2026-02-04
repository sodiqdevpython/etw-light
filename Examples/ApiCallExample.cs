using System;
using etw.Core;
using etw.Monitor;

namespace etw.Examples
{
    public static class ApiCallExample
    {
        public static void Run(EtwWrapper core)
        {
            var monitor = new ApiCallMonitor(core);
            monitor.OnCriticalAccess += (attacker, target, access, names) =>
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"{attacker} => {target} | Access: 0x{access:X} [{names}]");
                Console.ResetColor();
            };

            monitor.Subscribe();
            Console.WriteLine("API Call ishladi");
        }
    }
}