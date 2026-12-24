/*
Copyright (c) FufuLauncher Dev Team. All rights reserved.
Licensed under the MIT License.
*/

using FufuLauncher.Contracts.Services;
using FufuLauncher.Models;
using FufuLauncher.Services;

namespace FufuLauncher.ViewModels;

public partial class PluginViewModel
{
    private bool _isDlss5Enabled;
    private bool _isDlss5Available;
    private string _dlss5StatusText = string.Empty;
    private bool _syncingDlss5;
    private PluginItem? _dlss5PluginItem;

    public bool IsDlss5Enabled
    {
        get => _isDlss5Enabled;
        set
        {
            if (_isDlss5Enabled == value) return;
            _isDlss5Enabled = value;
            OnPropertyChanged();
            if (!_syncingDlss5) _ = SaveDlss5EnabledAsync(value);
        }
    }

    public bool IsDlss5Available
    {
        get => _isDlss5Available;
        private set
        {
            if (_isDlss5Available == value) return;
            _isDlss5Available = value;
            OnPropertyChanged();
        }
    }

    public string Dlss5StatusText
    {
        get => _dlss5StatusText;
        private set
        {
            if (_dlss5StatusText == value) return;
            _dlss5StatusText = value;
            OnPropertyChanged();
        }
    }

    public void RefreshDlss5State() => _ = LoadDlss5StateAsync();

    private async Task LoadDlss5StateAsync()
    {
        try
        {
            var settings = App.GetService<ILocalSettingsService>();
            var path = await settings.ReadSettingAsync(Dlss5IntegrationService.ResourcePathSettingKey);
            IsDlss5Available = Dlss5IntegrationService.IsValidPackageRoot(path?.ToString());
            var enabled = await Dlss5IntegrationService.IsEnabledAsync(settings);
            _syncingDlss5 = true;
            IsDlss5Enabled = enabled;
            _syncingDlss5 = false;
            Dlss5StatusText = !IsDlss5Available
                ? "请先在「其他设置」选择 DLSS5 资源包路径。"
                : !enabled
                    ? "DLSS5 v1.3 资源包 · 已关闭。"
                    : "DLSS5 v1.3 资源包 · 已启用（受「启动游戏时加载插件」总开关控制）。";
            SyncDlss5ItemState();
        }
        catch (Exception ex)
        {
            Dlss5StatusText = "读取 DLSS5 开关失败：" + ex.Message;
            SyncDlss5ItemState();
        }
    }

    /// <summary>
    /// Adds the built-in DLSS5 entry to the same collection as normal plugins so
    /// both the list and grid views render it with the exact same card template.
    /// It deliberately has no on-disk DLL/config; its UI events are routed to
    /// the DLSS5 settings instead.
    /// </summary>
    private void EnsureDlss5PluginItem()
    {
        _dlss5PluginItem ??= new PluginItem
        {
            IsDlss5 = true,
            FileName = "DLSS5_GI_Ready",
            DisplayName = "DLSS5 画质增强",
            Developer = "Silent Orbit",
            Description = "请先在「其他设置」选择 DLSS5 资源包路径。",
            FullPath = string.Empty,
            DirectoryPath = string.Empty,
            // Non-empty makes the standard plugin-config button visible. The
            // click is routed to Other settings before any file access.
            ConfigFilePath = "dlss5:settings",
            FileSize = 221201410,
            CustomFileSizeDisplay = "211 MB",
            DateModified = new DateTime(2026, 12, 24, 22, 0, 0),
            IsToggleEnabled = false,
            IsEnabled = false
        };
        if (!Plugins.Contains(_dlss5PluginItem)) Plugins.Insert(0, _dlss5PluginItem);
        SyncDlss5ItemState();
    }

    private void SyncDlss5ItemState()
    {
        if (_dlss5PluginItem == null) return;
        _dlss5PluginItem.IsEnabled = _isDlss5Enabled;
        _dlss5PluginItem.IsToggleEnabled = _isDlss5Available;
        _dlss5PluginItem.Description = _dlss5StatusText;
    }

    public async Task SetDlss5EnabledFromUiAsync(bool enabled)
    {
        try
        {
            var settings = App.GetService<ILocalSettingsService>();
            await Dlss5IntegrationService.SetEnabledAsync(settings, enabled);
            await LoadDlss5StateAsync();
        }
        catch (Exception ex)
        {
            Dlss5StatusText = "保存 DLSS5 开关失败：" + ex.Message;
            SyncDlss5ItemState();
        }
    }

    private async Task SaveDlss5EnabledAsync(bool enabled)
    {
        try
        {
            var settings = App.GetService<ILocalSettingsService>();
            await Dlss5IntegrationService.SetEnabledAsync(settings, enabled);
            await LoadDlss5StateAsync();
        }
        catch (Exception ex)
        {
            Dlss5StatusText = "保存 DLSS5 开关失败：" + ex.Message;
        }
    }
}
