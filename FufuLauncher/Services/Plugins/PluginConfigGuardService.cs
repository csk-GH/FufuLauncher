/*
Copyright (c) FufuLauncher Dev Team. All rights reserved.
Licensed under the MIT License.
*/

using FufuLauncher.Contracts.Services;

namespace FufuLauncher.Services;

public sealed class PluginConfigGuardService
{
    public PluginConfigGuardService(IDevBuildDetectionService devBuildDetection)
    {
        _ = devBuildDetection;
    }

    // The server-provided plugin config baseline (fufu.skin/config.ini) was
    // removed. Keep the injectable service so existing callers still resolve,
    // but never contact the network and never overwrite local configuration.
    public Task<bool> RefreshBaselineAsync(CancellationToken cancellationToken = default)
        => Task.FromResult(false);
}
