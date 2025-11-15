using System;
using System.Collections.Generic;
using System.Text;

namespace BarretBlake.Runners
{
    public static class Nimble
    {
        public static void Run()
        {
            var nimbleUrl = "https://nimblepros.com";
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = nimbleUrl,
                    UseShellExecute = true
                });
                Console.WriteLine($"Opened NimblePros website: {nimbleUrl}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to open NimblePros website. Please visit: {nimbleUrl}");
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
