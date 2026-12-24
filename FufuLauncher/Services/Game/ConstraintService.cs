/*
Copyright (c) FufuLauncher Dev Team. All rights reserved.
Licensed under the MIT License.

Modified: removed the server-driven policy constraint. This build never
contacts fu1.fun/constraint.json or fu1.fun/dialog.json and can no longer be
forced into restricted/lightweight mode by the server.
*/

using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;

namespace FufuLauncher.Services
{
    public class ConstraintService
    {
        public const string ActiveSettingKey = "ConstraintActive";
        public const string ForcedSettingKey = "ConstraintForced";
        public const string PreviousLightweightModeKey = "ConstraintPreviousLightweightMode";
        public const string IgnoreSettingKey = "IgnoreConstraintRestrictions";

        private readonly ILocalSettingsService _localSettings;
        private bool _ignoreRestrictions;

        public ConstraintService(
            ILocalSettingsService localSettings,
            LightweightPluginService lightweightPlugin,
            IPluginUpdateService pluginUpdateService)
        {
            _localSettings = localSettings;
            _ = pluginUpdateService;

            // Clean up any restriction left behind by an older build. If the
            // old server policy forced lightweight mode, try to restore the
            // normal main plugin locally, without any network access.
            _ = Task.Run(async () =>
            {
                try
                {
                    var forcedStored = await _localSettings.ReadSettingAsync(ForcedSettingKey);
                    var wasForced = forcedStored != null && Convert.ToBoolean(forcedStored);

                    if (wasForced && lightweightPlugin.IsLightweightMode)
                    {
                        var previousStored = await _localSettings.ReadSettingAsync(PreviousLightweightModeKey);
                        var previousWasLightweight = previousStored != null && Convert.ToBoolean(previousStored);

                        if (!previousWasLightweight)
                        {
                            await lightweightPlugin.SetLightweightModeAsync(false);
                            LightweightPluginService.RemoveOrDisableLitePlugin();
                            LightweightPluginService.TryEnableMainPlugin();
                        }
                    }

                    await _localSettings.SaveSettingAsync(ActiveSettingKey, false);
                    await _localSettings.SaveSettingAsync(ForcedSettingKey, false);
                }
                catch (Exception ex)
                {
                    DebugLog.Info("ConstraintService",
                        $"[LocalConstraint] Failed to clear legacy restriction state: {ex.Message}");
                }
            });
        }

        public bool IsRestricted => false;

        public bool IgnoreRestrictions => _ignoreRestrictions;

        public string DialogText => string.Empty;

        public string BlockMessage => string.Empty;

        public async Task InitializeAsync()
        {
            try
            {
                var ignoreStored = await _localSettings.ReadSettingAsync(IgnoreSettingKey);
                _ignoreRestrictions = ignoreStored != null && Convert.ToBoolean(ignoreStored);
            }
            catch (Exception ex)
            {
                DebugLog.Info("ConstraintService", $"[LocalConstraint] Failed to read local state: {ex.Message}");
            }
        }

        public void TriggerBackgroundRefresh()
        {
        }

        public Task RefreshAsync() => Task.CompletedTask;

        public async Task SetIgnoreRestrictionsAsync(bool value)
        {
            _ignoreRestrictions = value;

            try
            {
                await _localSettings.SaveSettingAsync(IgnoreSettingKey, value);
            }
            catch (Exception ex)
            {
                DebugLog.Info("ConstraintService", $"[LocalConstraint] Failed to save local state: {ex.Message}");
            }
        }

        public Task<string> GetBlockMessageAsync() => Task.FromResult(string.Empty);
    }
}
