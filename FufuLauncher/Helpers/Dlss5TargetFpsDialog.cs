/*
Copyright (c) FufuLauncher Dev Team. All rights reserved.
Licensed under the MIT License.
*/

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace FufuLauncher.Helpers;

public static class Dlss5TargetFpsDialog
{
    public static async Task<int?> PromptAsync(int initialFps)
    {
        if (App.MainWindow?.Content is not FrameworkElement root || root.XamlRoot == null)
            return Math.Clamp(initialFps, 30, 360);

        var box = new NumberBox
        {
            Minimum = 30,
            Maximum = 360,
            SmallChange = 5,
            LargeChange = 20,
            Value = Math.Clamp(initialFps, 30, 360),
            SpinButtonPlacementMode = NumberBoxSpinButtonPlacementMode.Compact,
        };
        var panel = new StackPanel { Spacing = 10 };
        panel.Children.Add(new TextBlock
        {
            Text = "请输入本次游戏的目标帧率（30–360）。这个值只影响 DLSS5 的启动配置。",
            TextWrapping = TextWrapping.Wrap,
        });
        panel.Children.Add(box);

        var dialog = new ContentDialog
        {
            XamlRoot = root.XamlRoot,
            Title = "DLSS5 目标帧率",
            Content = panel,
            PrimaryButtonText = "启动游戏",
            CloseButtonText = "取消",
            DefaultButton = ContentDialogButton.Primary,
        };
        if (await dialog.ShowAsync() != ContentDialogResult.Primary) return null;
        var value = double.IsNaN(box.Value) ? initialFps : (int)Math.Round(box.Value);
        return Math.Clamp(value, 30, 360);
    }
}
