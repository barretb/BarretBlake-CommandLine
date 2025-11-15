using System;
using System.Collections.Generic;
using System.Text;

namespace BarretBlake.Runners
{
    public static class YouTube
    {
        public static void Run()
        {
            var youTubeUrl = "https://www.youtube.com/@barretcodes";
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = youTubeUrl,
                    UseShellExecute = true
                });
                Console.WriteLine($"Opened YouTube channel: {youTubeUrl}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to open YouTube channel. Please visit: {youTubeUrl}");
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
