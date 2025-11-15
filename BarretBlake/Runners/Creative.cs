using System;
using System.Collections.Generic;
using System.Text;

namespace BarretBlake.Runners
{
    public static class Creative
    {
        public static void Run()
        {
            var creativeUrl = "https://creative.barretblake.com";
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = creativeUrl,
                    UseShellExecute = true
                });
                Console.WriteLine($"Opened creative website: {creativeUrl}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to open creative website. Please visit: {creativeUrl}");
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
