/*
Copyright (c) FufuLauncher Dev Team. All rights reserved.
Licensed under the MIT License.
*/

namespace Updater;

public static class ApiEndpoints
{
    public const string UpdateJsonUrl = "https://csk-gh.github.io/FufuLauncher/Update.json";
    public const string UpdateJsonFallbackUrl = "https://raw.githubusercontent.com/csk-GH/FufuLauncher/main/docs/Update.json";

    public const string GithubApiBase = "https://api.github.com";
    public const string GithubWebBase = "https://github.com";
    public const string GithubRepository = "csk-GH/FufuLauncher";
    public const string GithubTagsUrl = GithubApiBase + "/repos/" + GithubRepository + "/tags?per_page=100";

    // Original third-party CDN routes are intentionally disabled for this fork.
    public const string NodeBaseUrl = "";
    public const string NodeStatusUrl = "";
    public const string NodeSwitchUrl = "";
    public const string R2BaseUrl = "";

    public const string TestFileUrl = "https://raw.githubusercontent.com/moodlehq/moodle-exttests/master/test.html";
    public const string DownloadPageUrl = "https://github.com/csk-GH/FufuLauncher/releases/latest";
    public const string DownloadPagePassword = "";

    public static string GetInstallerFileName(string version) => $"FufuLauncher_Setup_v{version}.exe";

    public static string GetLatestReleaseDownloadUrl(string fileName) =>
        $"{GithubWebBase}/{GithubRepository}/releases/latest/download/{fileName}";

    public static string GetReleaseByTagUrl(string tagName) =>
        $"{GithubApiBase}/repos/{GithubRepository}/releases/tags/{Uri.EscapeDataString(tagName)}";

    public static string GetR2InstallerUrl(string version) =>
        $"{R2BaseUrl}/{GetInstallerFileName(version)}";

    public static string GetNodeDownloadUrl(string downloadPath) =>
        downloadPath.StartsWith("http", StringComparison.OrdinalIgnoreCase)
            ? downloadPath
            : $"{NodeBaseUrl}/{(downloadPath.StartsWith('/') ? downloadPath.Substring(1) : downloadPath)}";

    public static string GetMirrorUrl(string domain, string targetUrl) => $"https://{domain}/{targetUrl}";
}
