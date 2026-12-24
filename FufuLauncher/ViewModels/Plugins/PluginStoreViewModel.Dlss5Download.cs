/*
Copyright (c) FufuLauncher Dev Team. All rights reserved.
Licensed under the MIT License.
*/

using System.Diagnostics;
using System.IO;
using FufuLauncher.Helpers;
using FufuLauncher.Models;
using FufuLauncher.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.Storage.Pickers;

namespace FufuLauncher.ViewModels;

public partial class PluginStoreViewModel
{
    private const string Dlss5ArchiveFileName = "DLSS5_GI_Ready_v1.3_PreNR_RTX30_RTX50_20260905.7z";
    private const string Dlss5ExpectedSha256 = "95A87BC1B5C981A7AFA63E9E18BB68410B1697D3F20108418AC9B7A4050388CF";

    private sealed record Dlss5DownloadSource(string Label, string Detail, string Url);

    private static readonly Dlss5DownloadSource[] Dlss5DownloadSources =
    {
        new("Silent Orbit 的 GitHub 仓库（推荐）",
            "从本项目的 GitHub Release 下载；会自动应用「镜像加速」设置。",
            "https://github.com/csk-GH/FufuLauncher/releases/download/v1.7.3.6/" + Dlss5ArchiveFileName),
        new("原作者 Google Drive",
            "从原作者发布的 Google Drive 直链下载；适合能正常访问 Google 的网络。",
            "https://drive.usercontent.google.com/download?id=1d-aaUEo_ftRpY7mFCO7zUTugBKg7pW-j&export=download&confirm=t"),
    };

    private async Task InstallDlss5DirectAsync(PluginStoreItem item)
    {
        if (item.IsInstallInProgress || _installCts != null || IsStoreBusy) return;
        if (App.MainWindow?.Content is not FrameworkElement pageRoot || pageRoot.XamlRoot == null) return;

        var sourceDialog = new ContentDialog
        {
            Title = "下载 DLSS5 画质增强",
            Content = new StackPanel
            {
                Spacing = 10,
                Children =
                {
                    new TextBlock
                    {
                        Text = "完整资源包约 211 MB。请选择下载来源；下载完成后会用 SHA-256 校验文件完整性。",
                        TextWrapping = TextWrapping.Wrap,
                    },
                    new TextBlock
                    {
                        Text = "• GitHub：从本项目下载，推荐，可使用镜像加速。\n• Google Drive：从原作者发布页的直链下载，海外网络更合适。",
                        TextWrapping = TextWrapping.Wrap,
                    },
                },
            },
            PrimaryButtonText = "我的 GitHub（推荐）",
            SecondaryButtonText = "原作者 Google Drive",
            CloseButtonText = "取消",
            DefaultButton = ContentDialogButton.Primary,
            XamlRoot = pageRoot.XamlRoot,
        };

        ContentDialogResult sourceChoice;
        try
        {
            sourceChoice = await sourceDialog.ShowAsync();
        }
        catch (Exception ex)
        {
            DebugLog.Info("PluginStoreViewModel.Dlss5Download", $"[DLSS5] Source dialog failed: {ex.Message}");
            return;
        }
        if (sourceChoice == ContentDialogResult.None) return;
        var source = sourceChoice == ContentDialogResult.Primary ? Dlss5DownloadSources[0] : Dlss5DownloadSources[1];

        string? folder;
        try
        {
            StatusMessage = "请选择 DLSS5 资源包的保存文件夹…";
            folder = await FilePickerService.PickFolderAsync(
                null,
                PickerLocationId.Downloads,
                error => DebugLog.Info("PluginStoreViewModel.Dlss5Download", $"[DLSS5] Folder picker: {error}"));
        }
        catch (Exception ex)
        {
            DebugLog.Info("PluginStoreViewModel.Dlss5Download", $"[DLSS5] Folder picker failed: {ex.Message}");
            await ShowDlss5MessageAsync(pageRoot.XamlRoot, "无法选择保存文件夹", ex.Message);
            return;
        }

        if (string.IsNullOrWhiteSpace(folder))
        {
            StatusMessage = "已取消 DLSS5 资源包下载。";
            return;
        }
        Directory.CreateDirectory(folder);
        var destinationPath = Path.Combine(folder, Dlss5ArchiveFileName);
        var tempPath = destinationPath + ".download";

        if (File.Exists(destinationPath))
        {
            var overwrite = new ContentDialog
            {
                Title = "文件已存在",
                Content = $"保存位置已经有 {Dlss5ArchiveFileName}。\n\n{folder}\n\n是否用本次下载覆盖它？",
                PrimaryButtonText = "覆盖",
                CloseButtonText = "取消",
                DefaultButton = ContentDialogButton.Close,
                XamlRoot = pageRoot.XamlRoot,
            };
            if (await overwrite.ShowAsync() != ContentDialogResult.Primary)
            {
                StatusMessage = "已取消 DLSS5 资源包下载。";
                return;
            }
        }

        string? savedPath = null;
        string? errorMessage = null;
        var active = true;
        var cts = new CancellationTokenSource();
        _installCts = cts;
        IsStoreBusy = true;
        _installingPluginIds.Add(item.Id);
        item.IsInstallInProgress = true;
        item.State = StorePluginState.Installing;
        item.InstallProgress = 0;
        item.InstallProgressPercent = 0;
        item.DownloadedBytes = 0;
        item.TotalDownloadBytes = item.SizeBytes > 0 ? item.SizeBytes : 221201410;
        item.DownloadSpeedBytesPerSecond = 0;
        item.InstallStatusText = "正在下载 DLSS5 资源包…";
        StatusMessage = "正在连接下载来源…";

        var progress = new Progress<DownloadProgressInfo>(info =>
        {
            _dispatcher?.TryEnqueue(() =>
            {
                if (!active) return;
                item.InstallProgress = (int)Math.Round(info.Percent);
                item.InstallProgressPercent = info.Percent;
                item.InstallStatusText = $"正在下载 DLSS5：{info.Percent:0.0}%";
                item.DownloadedBytes = info.BytesDownloaded;
                item.TotalDownloadBytes = info.TotalBytes;
                item.DownloadSpeedBytesPerSecond = info.SpeedBytesPerSecond;
                var mb = 1024.0 * 1024.0;
                var total = info.TotalBytes > 0 ? info.TotalBytes / mb : 0;
                var speed = info.SpeedBytesPerSecond > 0 ? info.SpeedBytesPerSecond / mb : 0;
                StatusMessage = total > 0
                    ? $"正在下载 DLSS5：{info.Percent:0.0}% · {info.BytesDownloaded / mb:0.0}/{total:0.0} MB · {speed:0.0} MB/s"
                    : $"正在下载 DLSS5：{info.BytesDownloaded / mb:0.0} MB · {speed:0.0} MB/s";
            });
        });

        try
        {
            try { if (File.Exists(tempPath)) File.Delete(tempPath); } catch { }
            DebugLog.Info("PluginStoreViewModel.Dlss5Download",
                $"[DLSS5] Direct download from {source.Label} to {destinationPath}");
            await _storeService.DownloadFileAsync(source.Url, tempPath, progress, Dlss5ExpectedSha256,
                cancellationToken: cts.Token);
            File.Move(tempPath, destinationPath, true);
            active = false;
            savedPath = destinationPath;
            item.InstallProgress = 100;
            item.InstallProgressPercent = 100;
            item.InstallStatusText = "下载完成，SHA-256 校验通过";
            StatusMessage = "DLSS5 资源包下载完成，SHA-256 校验通过。";
        }
        catch (OperationCanceledException)
        {
            active = false;
            item.InstallStatusText = "下载已取消";
            StatusMessage = "已取消 DLSS5 资源包下载。";
        }
        catch (Exception ex)
        {
            active = false;
            errorMessage = ex.Message;
            item.InstallStatusText = "下载失败";
            StatusMessage = "DLSS5 资源包下载失败：" + ex.Message;
            DebugLog.Info("PluginStoreViewModel.Dlss5Download",
                $"[DLSS5] Direct download failed: {ex}");
        }
        finally
        {
            active = false;
            try { if (!string.IsNullOrEmpty(savedPath) && File.Exists(tempPath)) File.Delete(tempPath); } catch { }
            if (savedPath == null) { try { if (File.Exists(tempPath)) File.Delete(tempPath); } catch { } }
            if (ReferenceEquals(_installCts, cts)) _installCts = null;
            cts.Dispose();
            _installingPluginIds.Remove(item.Id);
            item.IsInstallInProgress = false;
            item.DownloadSpeedBytesPerSecond = 0;
            if (item.State == StorePluginState.Installing) item.State = StorePluginState.Available;
            IsStoreBusy = false;
        }

        if (savedPath != null)
        {
            var success = new StackPanel { Spacing = 8 };
            success.Children.Add(new TextBlock
            {
                Text = "DLSS5 v1.3 资源包已下载到：",
                TextWrapping = TextWrapping.Wrap,
            });
            success.Children.Add(new TextBlock
            {
                Text = savedPath,
                IsTextSelectionEnabled = true,
                TextWrapping = TextWrapping.Wrap,
            });
            success.Children.Add(new TextBlock
            {
                Text = "SHA-256 校验通过。\n\n请用 7-Zip 解压（解压密码：yuanshenqidong），然后在「其他设置 → DLSS5 画质增强」选择解压后的 DLSS5_GI_Ready 文件夹。",
                TextWrapping = TextWrapping.Wrap,
            });
            var dialog = new ContentDialog
            {
                Title = "DLSS5 资源包下载完成",
                Content = success,
                PrimaryButtonText = "打开所在文件夹",
                CloseButtonText = "完成",
                DefaultButton = ContentDialogButton.Primary,
                XamlRoot = pageRoot.XamlRoot,
            };
            if (await dialog.ShowAsync() == ContentDialogResult.Primary)
            {
                try
                {
                    Process.Start(new ProcessStartInfo("explorer.exe", $"/select,\"{savedPath}\"")
                    {
                        UseShellExecute = true,
                    });
                }
                catch (Exception ex)
                {
                    DebugLog.Info("PluginStoreViewModel.Dlss5Download",
                        $"[DLSS5] Failed to open Explorer: {ex.Message}");
                }
            }
        }
        else if (errorMessage != null)
        {
            await ShowDlss5MessageAsync(pageRoot.XamlRoot, "DLSS5 资源包下载失败",
                errorMessage + "\n\n可以重新点击安装，换一个下载来源或保存文件夹后再试。");
        }
    }

    private static async Task ShowDlss5MessageAsync(XamlRoot xamlRoot, string title, string message)
    {
        try
        {
            await new ContentDialog
            {
                Title = title,
                Content = new TextBlock { Text = message, TextWrapping = TextWrapping.Wrap },
                CloseButtonText = "确定",
                XamlRoot = xamlRoot,
            }.ShowAsync();
        }
        catch (Exception ex)
        {
            DebugLog.Info("PluginStoreViewModel.Dlss5Download", $"[DLSS5] Message dialog failed: {ex.Message}");
        }
    }
}
