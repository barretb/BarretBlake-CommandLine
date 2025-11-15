using System;
using System.Collections.Generic;
using System.Text;

namespace BarretBlake.Runners
{
    public static class Mastodon
    {
        public static void Run()
        {
            var mastadonUrl = "https://mastodon.social/@barretblake";
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = mastadonUrl,
                    UseShellExecute = true
                });
                Console.WriteLine($"Opened Mastadon profile: {mastadonUrl}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to open Mastadon profile. Please visit: {mastadonUrl}");
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
