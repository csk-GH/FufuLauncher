/*
Copyright (c) FufuLauncher Dev Team. All rights reserved.
Licensed under the MIT License.
*/

using Sentry;
using Sentry.Profiling;
using FufuLauncher.Helpers;

namespace FufuLauncher.Services;

/// <summary>
/// Starts Sentry only after the user has opted in. Sentry's own disk cache keeps
/// unsent events so a later launch (or a later network connection) can retry them.
/// </summary>
public static class SentryTelemetry
{
    private static readonly object Gate = new();
    private static IDisposable? _handle;
    private static bool _exitHookInstalled;

    public static void ApplyConsent(bool enabled)
    {
        lock (Gate)
        {
            var telemetry = TelemetryConfig.Current;
            if (!enabled || string.IsNullOrWhiteSpace(telemetry.SentryDsn))
            {
                StopLocked();
                return;
            }

            if (_handle != null) return;

            try
            {
                var tracesSampleRate = Math.Clamp(telemetry.SentryTracesSampleRate, 0.0, 1.0);
                var profilesSampleRate = Math.Clamp(telemetry.SentryProfilesSampleRate, 0.0, tracesSampleRate);
                var cacheDirectory = Path.Combine(AppPaths.RootDir, "TelemetryCache", "Sentry");
                Directory.CreateDirectory(cacheDirectory);

                _handle = SentrySdk.Init(options =>
                {
                    options.Dsn = telemetry.SentryDsn.Trim();
                    options.Debug = false;
                    options.AutoSessionTracking = true;
                    options.TracesSampleRate = tracesSampleRate;
                    options.ProfilesSampleRate = profilesSampleRate;
                    options.CacheDirectoryPath = cacheDirectory;
                    options.SendDefaultPii = false;

                    var version = typeof(SentryTelemetry).Assembly.GetName().Version;
                    options.Release = $"FufuLauncher@{version}";
                    options.Environment = "Production";

                    options.AddIntegration(new ProfilingIntegration(
                        TimeSpan.FromMilliseconds(500)
                    ));
                });

                if (!_exitHookInstalled)
                {
                    _exitHookInstalled = true;
                    AppDomain.CurrentDomain.ProcessExit += (_, _) =>
                    {
                        try
                        {
                            SentrySdk.Flush(TimeSpan.FromSeconds(2));
                        }
                        catch
                        {
                        }
                    };
                }
            }
            catch (Exception ex)
            {
                DebugLog.Info("SentryTelemetry", $"[Sentry] Initialization failed: {ex.Message}");
            }
        }
    }

    private static void StopLocked()
    {
        if (_handle == null) return;

        try
        {
            SentrySdk.Flush(TimeSpan.FromSeconds(2));
        }
        catch
        {
        }

        try
        {
            _handle.Dispose();
        }
        catch
        {
        }

        _handle = null;
    }
}
