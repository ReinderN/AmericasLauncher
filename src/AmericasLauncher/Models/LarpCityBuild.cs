// SPDX-License-Identifier: GPL-2.0-only
using System.IO;

namespace AmericasLauncher.Models;

internal sealed record LarpCityBuild(string? Platform)
{
    // FULL and UPDATE archives both replace BUILD.txt, including when installed by hand.
    public static LarpCityBuild Read(string folder)
    {
        try
        {
            var header = File.ReadLines(Path.Combine(folder, "BUILD.txt")).FirstOrDefault() ?? "";
            bool Has(string text) => header.Contains(text, StringComparison.OrdinalIgnoreCase);
            var platform = Has("Linux") ? "Linux" : Has("AMD") ? "Windows-AMD" : Has("NVIDIA") ? "Windows-Nvidia" : null;
            return new(platform);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return new(Platform: null);
        }
    }

    public bool CanUpdate(string folder, string selectedPlatform)
    {
        if (!string.Equals(Platform, selectedPlatform, StringComparison.OrdinalIgnoreCase)) return false;
        var bin = Path.Combine(folder, "bin");
        if (!File.Exists(Path.Combine(bin, "larp.exe"))) return false;
        try
        {
            // UPDATE archives omit the runtime DLLs shipped with the FULL build.
            foreach (var name in new[] { "dlss", "fsr", "D3D12" })
            {
                var dir = Path.Combine(bin, name);
                if (!Directory.Exists(dir) || !Directory.EnumerateFiles(dir, "*.dll").Any()) return false;
            }
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }
}
