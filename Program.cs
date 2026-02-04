using System;
using etw.Examples;
using etw.Core;

namespace etw
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (var core = new EtwWrapper())
            {
                try
                {
                    core.Start();
                    ApiCallExample.Run(core);
                    FileExample.Run(core);
                    ImageLoadExample.Run(core);
                    NetworkExample.Run(core);
                    ProcessExample.Run(core);
                    RegistryExample.Run(core);
                    ThreadExample.Run(core);
                    Console.ReadLine();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Xato kedti {ex.Message}");
                }
                finally
                {
                    core.Stop();
                    Console.WriteLine("etw to'xtadi.");
                }
            }
        }
    }
}