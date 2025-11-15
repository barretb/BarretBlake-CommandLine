using System;
using System.Collections.Generic;
using System.Text;

namespace BarretBlake.Runners
{
    public static class LinkedIn
    {
        public static void Run()
        {
            var linkedInUrl = "https://www.linkedin.com/in/barretblake/";
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = linkedInUrl,
                    UseShellExecute = true
                });
                Console.WriteLine($"Opened LinkedIn profile: {linkedInUrl}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to open LinkedIn profile. Please visit: {linkedInUrl}");
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
