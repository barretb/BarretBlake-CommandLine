using System;
using System.Collections.Generic;
using System.Text;

namespace BarretBlake.Runners
{
    public static class GitHub
    {
        public static void Run()
        {
            var github = "https://github.com/barretb";
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = github,
                    UseShellExecute = true
                });
                Console.WriteLine($"Opened creative website: {github}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to open creative website. Please visit: {github}");
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
