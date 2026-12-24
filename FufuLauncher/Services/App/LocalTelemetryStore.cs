/*
Copyright (c) FufuLauncher Dev Team. All rights reserved.
Licensed under the MIT License.
*/

using System.Text;
using System.Text.Json;

namespace FufuLauncher.Services;

/// <summary>
/// Local, file-based telemetry sink. It only writes when LocalTelemetryDirectory is
/// configured; it never sends anything over the network.
/// </summary>
public static class LocalTelemetryStore
{
    private static readonly object Gate = new();

    public static bool HasConfiguredDirectory(TelemetrySettings telemetry)
    {
        try
        {
            return !string.IsNullOrWhiteSpace(telemetry.LocalTelemetryDirectory)
                   && Path.IsPathFullyQualified(telemetry.LocalTelemetryDirectory.Trim());
        }
        catch
        {
            return false;
        }
    }

    public static bool TryAppendJsonLine(string fileName, object payload)
    {
        try
        {
            var telemetry = TelemetryConfig.Current;
            if (!HasConfiguredDirectory(telemetry)) return false;

            var directory = telemetry.LocalTelemetryDirectory.Trim();
            Directory.CreateDirectory(directory);
            var line = JsonSerializer.Serialize(payload);
            lock (Gate)
            {
                File.AppendAllText(Path.Combine(directory, fileName), line + Environment.NewLine,
                    new UTF8Encoding(false));
            }

            return true;
        }
        catch
        {
            return false;
        }
    }

    public static void RecordCrash(Exception ex, string source)
    {
        TryAppendJsonLine("crashes.jsonl", new Dictionary<string, object?>
        {
            ["time"] = DateTimeOffset.Now.ToString("O"),
            ["source"] = source,
            ["type"] = ex.GetType().FullName ?? ex.GetType().Name,
            ["message"] = ex.Message,
            ["stack"] = ex.StackTrace
        });
    }
}
