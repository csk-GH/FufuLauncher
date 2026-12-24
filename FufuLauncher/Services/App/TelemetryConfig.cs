/*
Copyright (c) FufuLauncher Dev Team. All rights reserved.
Licensed under the MIT License.
*/

using System.Text.Json;

namespace FufuLauncher.Services;

/// <summary>
/// Locally supplied telemetry destinations. Empty values mean no telemetry is sent.
/// The original author's endpoints and tokens are intentionally not present.
/// </summary>
public sealed class TelemetrySettings
{
    public string SentryDsn { get; set; } = string.Empty;

    public double SentryTracesSampleRate { get; set; } = 0.05;

    public double SentryProfilesSampleRate { get; set; } = 0.0;

    public string LocalTelemetryDirectory { get; set; } = string.Empty;

    public string AuditChallengeUrl { get; set; } = string.Empty;

    public string AuditSubmitUrl { get; set; } = string.Empty;

    public string AuditToken { get; set; } = string.Empty;
}

public static class TelemetryConfig
{
    private static readonly Lazy<TelemetrySettings> LazySettings =
        new(Load, LazyThreadSafetyMode.ExecutionAndPublication);

    public static TelemetrySettings Current => LazySettings.Value;

    private static TelemetrySettings Load()
    {
        try
        {
            var path = Path.Combine(AppContext.BaseDirectory, "Telemetry.json");
            if (!File.Exists(path)) return new TelemetrySettings();

            return JsonSerializer.Deserialize<TelemetrySettings>(File.ReadAllText(path),
                       new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                   ?? new TelemetrySettings();
        }
        catch
        {
            return new TelemetrySettings();
        }
    }
}
