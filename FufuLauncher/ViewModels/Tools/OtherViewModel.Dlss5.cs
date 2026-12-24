/*
Copyright (c) FufuLauncher Dev Team. All rights reserved.
Licensed under the MIT License.
*/

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FufuLauncher.Helpers;
using FufuLauncher.Services;
using Windows.Storage.Pickers;

namespace FufuLauncher.ViewModels;

public partial class OtherViewModel
{
    [ObservableProperty] private string _dlss5ResourcePath = string.Empty;
    [ObservableProperty] private string _dlss5PathStatus = string.Empty;

    public IAsyncRelayCommand BrowseDlss5PathCommand { get; private set; } = null!;
    public IAsyncRelayCommand ApplyDlss5PathCommand { get; private set; } = null!;

    private void InitializeDlss5Commands()
    {
        BrowseDlss5PathCommand = new AsyncRelayCommand(BrowseDlss5PathAsync);
        ApplyDlss5PathCommand = new AsyncRelayCommand(ApplyDlss5PathAsync);
    }

    private async Task LoadDlss5PathAsync()
    {
        var value = await _localSettingsService.ReadSettingAsync(Dlss5IntegrationService.ResourcePathSettingKey);
        Dlss5ResourcePath = value?.ToString() ?? string.Empty;
        Dlss5PathStatus = Dlss5IntegrationService.IsValidPackageRoot(Dlss5ResourcePath)
            ? "路径有效"
            : "请选择包含 unlockfps_nc.exe、fps_config.json 和 payload 的 DLSS5 资源包文件夹。";
    }

    private async Task BrowseDlss5PathAsync()
    {
        try
        {
            var path = await FilePickerService.PickFolderAsync(
                null,
                PickerLocationId.ComputerFolder,
                msg => Dlss5PathStatus = msg);
            if (string.IsNullOrWhiteSpace(path)) return;
            Dlss5ResourcePath = path;
            await ApplyDlss5PathAsync();
        }
        catch (Exception ex)
        {
            Dlss5PathStatus = "选择 DLSS5 文件夹失败：" + ex.Message;
        }
    }

    private async Task ApplyDlss5PathAsync()
    {
        var normalized = Dlss5IntegrationService.NormalizeRoot(Dlss5ResourcePath);
        if (normalized.Length == 0)
        {
            Dlss5PathStatus = "路径无效：请选择 DLSS5_GI_Ready 资源包文件夹。";
            return;
        }
        Dlss5ResourcePath = normalized;
        await _localSettingsService.SaveSettingAsync(Dlss5IntegrationService.ResourcePathSettingKey, normalized);
        Dlss5PathStatus = "已保存。DLSS5 插件开关可在「插件」页面查看。";
    }
}
