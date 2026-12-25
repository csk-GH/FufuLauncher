/*
Copyright (c) FufuLauncher Dev Team. All rights reserved.
Licensed under the MIT License.
*/

using System.Diagnostics;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;

namespace FufuLauncher.Services;

/// <summary>
/// Local-only bridge between FufuLauncher's plugin UI and a separately installed
/// DLSS5_GI_Ready package. No files are downloaded by this class.
/// </summary>
public static class Dlss5IntegrationService
{
    public const string EnabledSettingKey = "Dlss5PluginEnabled";
    public const string ResourcePathSettingKey = "Dlss5ResourcePath";
    public const string LastTargetFpsSettingKey = "Dlss5LastTargetFps";
    private const string PreviousFpsUnlockSettingKey = "Dlss5PreviousFpsUnlock";

    public static string NormalizeRoot(string? path)
    {
        var value = (path ?? string.Empty).Trim().Trim('"').Trim();
        if (value.Length == 0) return string.Empty;
        if (IsPackageRoot(value)) return Path.GetFullPath(value);

        var child = Path.Combine(value, "DLSS5_GI_Ready");
        return IsPackageRoot(child) ? Path.GetFullPath(child) : string.Empty;
    }

    public static bool IsValidPackageRoot(string? path) => NormalizeRoot(path).Length > 0;

    private static bool IsPackageRoot(string path) =>
        Directory.Exists(path) &&
        File.Exists(Path.Combine(path, "unlockfps_nc.exe")) &&
        (File.Exists(Path.Combine(path, "fps_config.json")) ||
         File.Exists(Path.Combine(path, "payload", "_internal", "configure_and_start.ps1"))) &&
        File.Exists(Path.Combine(path, "payload", "ReShade", "ReShade64.dll")) &&
        File.Exists(Path.Combine(path, "payload", "Bridge", "Dx11FsrBridge.dll")) &&
        File.Exists(Path.Combine(path, "payload", "OptiScaler", "OptiScaler.dll"));

    public static async Task<bool> IsEnabledAsync(ILocalSettingsService settings)
    {
        var value = await settings.ReadSettingAsync(EnabledSettingKey);
        return value != null && Convert.ToBoolean(value);
    }

    public static async Task SetEnabledAsync(ILocalSettingsService settings, bool enabled)
    {
        await settings.SaveSettingAsync(EnabledSettingKey, enabled);
        if (!enabled) await RestoreFpsUnlockAsync(settings);
    }

    /// <summary>
    /// Updates only the DLSS5 package's launch config for this launch. The selected
    /// FufuLauncher plugins (when injection is enabled) are loaded after the
    /// ReShade/Bridge/OptiScaler chain, like the manually verified launch order.
    /// </summary>
    public static async Task PrepareLaunchAsync(ILocalSettingsService settings, string root, string gameExePath, int targetFps)
    {
        root = NormalizeRoot(root);
        if (!IsValidPackageRoot(root)) throw new InvalidOperationException("DLSS5 资源包路径无效。");

        // The original v1.3 script has an explicit -NrProfile parameter
        // (auto/rtx30/rtx50). Only RTX 40 receives an override; RTX 30/50 and
        // unknown adapters keep the original auto-detection flow unchanged.
        var gpu = SystemEnvironmentHelper.GetGpuInfo();
        var experimentalNrProfile = Dlss5GpuProfilePolicy.ResolveNrProfileOverride(
            gpu.Vendor, gpu.Series, gpu.Name);

        var configPath = Path.Combine(root, "fps_config.json");
        if (experimentalNrProfile != null)
        {
            // Re-apply the explicit profile even when fps_config.json exists,
            // so an RTX 40 package previously configured as 50 is moved to 30.
            await InitializePackageAsync(root, gameExePath, experimentalNrProfile);
        }
        else if (!File.Exists(configPath))
        {
            await InitializePackageAsync(root, gameExePath);
        }

        var config = JsonNode.Parse(await File.ReadAllTextAsync(configPath))?.AsObject()
                     ?? throw new InvalidOperationException("DLSS5 配置文件无法读取。");

        var previousUnlock = await settings.ReadSettingAsync(PreviousFpsUnlockSettingKey);
        if (string.IsNullOrEmpty(previousUnlock?.ToString()))
            await settings.SaveSettingAsync(PreviousFpsUnlockSettingKey, GetBuiltInFpsUnlock(root));
        SetBuiltInFpsUnlock(false);

        config["GamePath"] = gameExePath;
        config["AutoStart"] = true;
        config["StartMinimized"] = true;
        config["PopupWindow"] = false;
        config["Fullscreen"] = false;
        config["FPSTarget"] = Math.Clamp(targetFps, 30, 360);
        // Suppress the upstream FPS Unlocker's own update prompt.
        config["LastVersionNotify"] = 253402300799L;

        var dlls = new JsonArray();
        dlls.Add(Path.Combine(root, "payload", "ReShade", "ReShade64.dll"));
        dlls.Add(Path.Combine(root, "payload", "Bridge", "Dx11FsrBridge.dll"));
        dlls.Add(Path.Combine(root, "payload", "OptiScaler", "OptiScaler.dll"));
        var pluginsDir = Path.Combine(AppContext.BaseDirectory, "Plugins");
        if (Directory.Exists(pluginsDir))
        {
            foreach (var dll in Directory.GetFiles(pluginsDir, "*.dll", SearchOption.AllDirectories)
                         .OrderBy(p => p, StringComparer.OrdinalIgnoreCase))
                dlls.Add(dll);
        }
        config["DllList"] = dlls;

        var temp = configPath + ".tmp";
        await File.WriteAllTextAsync(temp, config.ToJsonString(new System.Text.Json.JsonSerializerOptions { WriteIndented = true }), System.Text.Encoding.UTF8);
        File.Move(temp, configPath, true);
        await settings.SaveSettingAsync(LastTargetFpsSettingKey, Math.Clamp(targetFps, 30, 360));
    }

    /// <summary>
    /// A freshly extracted DLSS5 archive has no fps_config.json yet; the
    /// package normally creates it on its first batch run. Run its supported
    /// ConfigureOnly mode once so the integrated launch works without the user
    /// having to run a separate .bat file first.
    /// </summary>
    private static async Task InitializePackageAsync(string root, string gameExePath, string? nrProfileOverride = null)
    {
        var script = Path.Combine(root, "payload", "_internal", "configure_and_start.ps1");
        if (!File.Exists(script))
            throw new InvalidOperationException("DLSS5 资源包缺少配置脚本，请重新解压完整资源包。");

        var startInfo = new ProcessStartInfo
        {
            FileName = "powershell.exe",
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };
        startInfo.ArgumentList.Add("-NoProfile");
        startInfo.ArgumentList.Add("-ExecutionPolicy");
        startInfo.ArgumentList.Add("Bypass");
        startInfo.ArgumentList.Add("-File");
        startInfo.ArgumentList.Add(script);
        startInfo.ArgumentList.Add("-GamePath");
        startInfo.ArgumentList.Add(gameExePath);
        if (!string.IsNullOrEmpty(nrProfileOverride))
        {
            startInfo.ArgumentList.Add("-NrProfile");
            startInfo.ArgumentList.Add(nrProfileOverride);
        }
        startInfo.ArgumentList.Add("-ConfigureOnly");

        using var process = Process.Start(startInfo)
                            ?? throw new InvalidOperationException("无法初始化 DLSS5 资源包。");
        var stdout = process.StandardOutput.ReadToEndAsync();
        var stderr = process.StandardError.ReadToEndAsync();
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        try
        {
            await process.WaitForExitAsync(timeout.Token);
        }
        catch (OperationCanceledException)
        {
            try
            {
                if (!process.HasExited) process.Kill(entireProcessTree: true);
            }
            catch
            {
            }
            throw new InvalidOperationException(
                "DLSS5 资源包配置脚本超过 30 秒未完成。请确认显卡受资源包支持；" +
                "RTX 40 系为实验性兼容，若仍卡住请退出芙芙并检查资源包是否完整。");
        }
        if (process.ExitCode != 0 || !File.Exists(Path.Combine(root, "fps_config.json")))
        {
            var detail = (await stderr).Trim();
            if (detail.Length == 0) detail = (await stdout).Trim();
            throw new InvalidOperationException(
                "DLSS5 资源包初始化失败" + (detail.Length > 0 ? "：" + detail : $"（退出码 {process.ExitCode}）"));
        }
    }

    private static string GetBuiltInFpsUnlock(string root)
    {
        var config = Path.Combine(AppContext.BaseDirectory, "Plugins", "FuFuPlugin", "config.ini");
        if (!File.Exists(config)) return "1";
        var lines = File.ReadAllLines(config);
        var value = FindIniValue(lines, "FpsUnlock", "Value");
        return value ?? "1";
    }

    private static void SetBuiltInFpsUnlock(bool enabled)
    {
        var config = Path.Combine(AppContext.BaseDirectory, "Plugins", "FuFuPlugin", "config.ini");
        if (!File.Exists(config)) return;
        var lines = File.ReadAllLines(config).ToList();
        var changed = SetIniValue(lines, "FpsUnlock", "Value", enabled ? "1" : "0");
        if (changed) File.WriteAllLines(config, lines);
    }

    private static async Task RestoreFpsUnlockAsync(ILocalSettingsService settings)
    {
        var previous = await settings.ReadSettingAsync(PreviousFpsUnlockSettingKey);
        if (previous != null && previous.ToString() == "1") SetBuiltInFpsUnlock(true);
        // Remove the saved previous value by saving an empty marker; the next
        // DLSS5 launch will capture the then-current setting again.
        await settings.SaveSettingAsync(PreviousFpsUnlockSettingKey, string.Empty);
    }

    private static string? FindIniValue(string[] lines, string section, string key)
    {
        var current = string.Empty;
        foreach (var line in lines)
        {
            var t = line.Trim();
            if (t.StartsWith('[') && t.EndsWith(']')) current = t[1..^1];
            else if (current.Equals(section, StringComparison.OrdinalIgnoreCase))
            {
                var eq = t.IndexOf('=');
                if (eq > 0 && t[..eq].Trim().Equals(key, StringComparison.OrdinalIgnoreCase))
                    return t[(eq + 1)..].Trim();
            }
        }
        return null;
    }

    private static bool SetIniValue(List<string> lines, string section, string key, string value)
    {
        var current = string.Empty;
        for (var i = 0; i < lines.Count; i++)
        {
            var t = lines[i].Trim();
            if (t.StartsWith('[') && t.EndsWith(']')) { current = t[1..^1]; continue; }
            if (!current.Equals(section, StringComparison.OrdinalIgnoreCase)) continue;
            var eq = t.IndexOf('=');
            if (eq <= 0 || !t[..eq].Trim().Equals(key, StringComparison.OrdinalIgnoreCase)) continue;
            var indent = lines[i][..(lines[i].Length - lines[i].TrimStart().Length)];
            lines[i] = indent + key + " = " + value;
            return true;
        }
        return false;
    }
}
