/*
Copyright (c) FufuLauncher Dev Team. All rights reserved.
Licensed under the MIT License.
*/

using System.Text.RegularExpressions;

namespace FufuLauncher.Services;

/// <summary>
/// Selects the one explicit profile override needed by this integration.
/// RTX 30/50 and unknown adapters return null so the package's original
/// auto-detection flow stays in charge. Only NVIDIA RTX 40 series use the
/// package's explicit -NrProfile rtx30 parameter as an experimental fallback.
/// </summary>
public static class Dlss5GpuProfilePolicy
{
    public const string Rtx30Profile = "rtx30";

    private static readonly Regex Rtx40NamePattern = new(
        @"\bRTX\s*40\d{2}\b",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    public static string? ResolveNrProfileOverride(string? vendor, string? series, string? gpuName)
    {
        if (!string.Equals(vendor?.Trim(), "NVIDIA", StringComparison.OrdinalIgnoreCase))
            return null;

        if (string.Equals(series?.Trim(), "40", StringComparison.OrdinalIgnoreCase))
            return Rtx30Profile;

        // Main-GPU detection already supplies Series. Keep a narrow fallback
        // for adapters whose name is recognizable but whose series is empty.
        if (!string.IsNullOrWhiteSpace(gpuName) && Rtx40NamePattern.IsMatch(gpuName))
            return Rtx30Profile;

        return null;
    }
}
