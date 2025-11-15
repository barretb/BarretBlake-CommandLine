using System;
using System.Collections.Generic;
using System.Text;

namespace BarretBlake.Runners
{
    public static class BlueSky
    {
        public static void Run()
        {
            var blueSkyUrl = "https://bsky.app/profile/barretblake.dev";
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = blueSkyUrl,
                    UseShellExecute = true
                });
                Console.WriteLine($"Opened BlueSky profile: {blueSkyUrl}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to open BlueSky profile. Please visit: {blueSkyUrl}");
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
