/*
Copyright (c) FufuLauncher Dev Team. All rights reserved.
Licensed under the MIT License.
*/

using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;

namespace FufuLauncher.Services
{
    public static class TelemetryOptIn
    {
        public const string ConfirmedKey = LocalSettingsService.IsTelemetryOptInConfirmedKey;

        public static async Task<bool> ResolveEnabledAsync(ILocalSettingsService settings)
        {
            var enabled = false;
            try
            {
                if (IsOn(await settings.ReadSettingAsync(LocalSettingsService.IsTelemetryEnabledKey)))
                {
                    if (IsOn(await settings.ReadSettingAsync(ConfirmedKey)))
                    {
                        enabled = true;
                    }
                    else
                    {
                        await settings.TrySaveSettingAsync(LocalSettingsService.IsTelemetryEnabledKey, false);
                        DebugLog.Info("TelemetryOptIn",
                            "[Telemetry] Enabled without a manual opt-in, disabled silently");
                    }
                }
            }
            catch (Exception ex)
            {
                DebugLog.Info("TelemetryOptIn", $"[Telemetry] Opt-in guard failed: {ex.Message}");
            }

            SentryTelemetry.ApplyConsent(enabled);
            return enabled;
        }

        public static async Task SaveUserChoiceAsync(ILocalSettingsService settings, bool enabled)
        {
            try
            {
                await settings.TrySaveSettingAsync(LocalSettingsService.IsTelemetryEnabledKey, enabled);

                if (enabled)
                {
                    await settings.TrySaveSettingAsync(ConfirmedKey, true);
                }
            }
            catch (Exception ex)
            {
                DebugLog.Info("TelemetryOptIn", $"[Telemetry] Failed to save telemetry choice: {ex.Message}");
            }

            SentryTelemetry.ApplyConsent(enabled);
        }

        private static bool IsOn(object? stored)
        {
            try
            {
                return stored != null && Convert.ToBoolean(stored);
            }
            catch
            {
                return false;
            }
        }
    }
}
