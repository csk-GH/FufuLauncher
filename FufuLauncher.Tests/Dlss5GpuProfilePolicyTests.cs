using FufuLauncher.Services;
using Xunit;

namespace FufuLauncher.Tests;

public sealed class Dlss5GpuProfilePolicyTests
{
    [Theory]
    [InlineData("NVIDIA", "30", "NVIDIA GeForce RTX 3060", null)]
    [InlineData("NVIDIA", "30", "NVIDIA GeForce RTX 3070 Ti Laptop GPU", null)]
    [InlineData("NVIDIA", "50", "NVIDIA GeForce RTX 5060 Laptop GPU", null)]
    [InlineData("NVIDIA", "50", "NVIDIA GeForce RTX 5090", null)]
    [InlineData("NVIDIA", "40", "NVIDIA GeForce RTX 4060 Laptop GPU", "rtx30")]
    [InlineData("NVIDIA", "40", "NVIDIA GeForce RTX 4090", "rtx30")]
    [InlineData("NVIDIA", "", "NVIDIA GeForce RTX 4070 Laptop GPU", "rtx30")]
    [InlineData("NVIDIA", "", "NVIDIA GeForce RTX 3080", null)]
    [InlineData("NVIDIA", "", "NVIDIA GeForce RTX 5080", null)]
    [InlineData("NVIDIA", "20", "NVIDIA GeForce RTX 2080", null)]
    [InlineData("NVIDIA", "", "NVIDIA GeForce GTX 1660", null)]
    [InlineData("AMD", "", "AMD Radeon RX 7900 XTX", null)]
    [InlineData("Intel", "", "Intel(R) UHD Graphics", null)]
    [InlineData("Unknown", "", "Unknown", null)]
    public void OnlyNvidiaRtx40UsesRtx30Override(string vendor, string series, string name, string? expected)
    {
        Assert.Equal(expected, Dlss5GpuProfilePolicy.ResolveNrProfileOverride(vendor, series, name));
    }

    [Fact]
    public void OverrideNeverSelectsRtx50()
    {
        Assert.Equal("rtx30", Dlss5GpuProfilePolicy.ResolveNrProfileOverride(
            "NVIDIA", "40", "NVIDIA GeForce RTX 4060 Laptop GPU"));
    }
}
