using System;
using System.Collections.Generic;
using System.Text;

namespace BarretBlake.Runners
{
    public static class Blog
    {
        public static void Run()
        {
            var blogUrl = "https://barretblake.dev";
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = blogUrl,
                    UseShellExecute = true
                });
                Console.WriteLine($"Opened blog: {blogUrl}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to open blog. Please visit: {blogUrl}");
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
