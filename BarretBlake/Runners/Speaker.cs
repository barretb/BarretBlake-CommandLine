using System;
using System.Collections.Generic;
using System.Text;

namespace BarretBlake.Runners
{
    public static class Speaker
    {
        public static void Run()
        {
            var speakerUrl = "https://sessionize.com/barretblake/";
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = speakerUrl,
                    UseShellExecute = true
                });
                Console.WriteLine($"Opened Speaker Deck profile: {speakerUrl}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to open Speaker Deck profile. Please visit: {speakerUrl}");
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
