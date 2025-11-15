using System;
using System.Collections.Generic;
using System.Text;

namespace BarretBlake.Runners
{
    public static class MVP
    {
        public static void Run()
        {
            var mvpUrl = "https://mvp.microsoft.com/en-US/mvp/profile/1ad9b117-8886-ed11-aad1-000d3a197333";
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = mvpUrl,
                    UseShellExecute = true
                });
                Console.WriteLine($"Opened Microsoft MVP profile: {mvpUrl}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to open Microsoft MVP profile. Please visit: {mvpUrl}");
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
