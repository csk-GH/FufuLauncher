/*
Copyright (c) FufuLauncher Dev Team. All rights reserved.
Licensed under the MIT License.
*/

using System.Diagnostics;
using FufuLauncher.Helpers;

namespace FufuLauncher.Services;

public partial class GameLauncherService
{
    /// <summary>
    /// The global "启动游戏时加载插件" switch is authoritative. When it is off this
    /// method returns null without touching the DLSS5 package, so no plugin of any
    /// kind is injected. When it is on, an enabled DLSS5 entry replaces the normal
    /// injection launch with the package's own unlocker/injection chain.
    /// </summary>
    private async Task<LaunchResult?> TryLaunchDlss5Async(string gameExePath, LaunchFlowLog logBuilder, CancellationToken cancellationToken)
    {
        if (!await GetUseInjectionAsync()) return null;
        if (!await Dlss5IntegrationService.IsEnabledAsync(_localSettingsService)) return null;

        var savedPath = await _localSettingsService.ReadSettingAsync(Dlss5IntegrationService.ResourcePathSettingKey);
        var root = Dlss5IntegrationService.NormalizeRoot(savedPath?.ToString());
        if (root.Length == 0)
        {
            logBuilder.AppendLine("[DLSS5] Enabled but resource path is invalid");
            return new LaunchResult
            {
                Success = false,
                ErrorMessage = "DLSS5 资源包路径无效，请到「其他设置」重新选择 DLSS5 资源包文件夹。",
                DetailLog = logBuilder.ToString(),
            };
        }

        var lastFps = await _localSettingsService.ReadSettingAsync(Dlss5IntegrationService.LastTargetFpsSettingKey);
        var initialFps = 120;
        if (lastFps != null) int.TryParse(lastFps.ToString(), out initialFps);
        var fps = await Dlss5TargetFpsDialog.PromptAsync(initialFps);
        if (fps == null)
        {
            logBuilder.AppendLine("[DLSS5] User cancelled target FPS selection");
            return new LaunchResult { Cancelled = true, DetailLog = logBuilder.ToString() };
        }

        cancellationToken.ThrowIfCancellationRequested();
        try
        {
            var gpuProfile = Dlss5IntegrationService.ResolveGpuProfileOverride();
            await Dlss5IntegrationService.PrepareLaunchAsync(_localSettingsService, root, gameExePath, fps.Value);
            if (!string.IsNullOrEmpty(gpuProfile))
                logBuilder.AppendLine($"[DLSS5] GPU profile override: {gpuProfile} (RTX 40 uses RTX 30 profile experimentally)");
            else
                logBuilder.AppendLine("[DLSS5] GPU profile override: none (package default)");
            logBuilder.AppendLine($"[DLSS5] Prepared launch: root='{root}', target FPS={fps.Value}");

            var startInfo = new ProcessStartInfo
            {
                FileName = Path.Combine(root, "unlockfps_nc.exe"),
                WorkingDirectory = root,
                // Need env vars for profile override; UseShellExecute must be false.
                UseShellExecute = false,
            };
            if (!string.IsNullOrEmpty(gpuProfile))
            {
                startInfo.Environment["DLSS5_GPU_PROFILE"] = gpuProfile;
                startInfo.Environment["FORCE_GPU_PROFILE"] = gpuProfile;
                startInfo.Environment["GPU_PROFILE"] = gpuProfile;
            }
            Process.Start(startInfo);
            logBuilder.AppendLine("[DLSS5] Started unlockfps_nc.exe");
            return new LaunchResult { Success = true, DetailLog = logBuilder.ToString() };
        }
        catch (Exception ex)
        {
            logBuilder.AppendLine($"[DLSS5] Launch failed: {ex.Message}");
            return new LaunchResult
            {
                Success = false,
                ErrorMessage = "DLSS5 启动失败：" + ex.Message,
                DetailLog = logBuilder.ToString(),
            };
        }
    }
}
