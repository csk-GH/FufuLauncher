/*
Copyright (c) FufuLauncher Dev Team. All rights reserved.
Licensed under the MIT License.
*/

using FufuLauncher.Contracts.Services;
using FufuLauncher.Services;

namespace FufuLauncher.ViewModels;

public partial class PluginViewModel
{
    private bool _isDlss5Enabled;
    private bool _isDlss5Available;
    private string _dlss5StatusText = string.Empty;
    private bool _syncingDlss5;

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
            var injection = await settings.ReadSettingAsync("UseInjection");
            _syncingDlss5 = true;
            IsDlss5Enabled = enabled;
            _syncingDlss5 = false;
            Dlss5StatusText = !IsDlss5Available
                ? "请先在「其他设置」选择 DLSS5 资源包路径。"
                : !enabled
                    ? "已关闭。"
                    : injection != null && Convert.ToBoolean(injection)
                        ? "已启用：点击「启动游戏」后会先询问目标帧率，再使用 DLSS5 启动。"
                        : "已启用，但主界面的「启动游戏时加载插件」是关闭的；此时不会加载任何插件。";
        }
        catch (Exception ex)
        {
            Dlss5StatusText = "读取 DLSS5 开关失败：" + ex.Message;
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
