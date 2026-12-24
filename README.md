# FufuLauncher（Silent Orbit 自维护更新仓库）

这里是 Silent Orbit 接手维护的芙芙启动器源码与发布仓库。本仓库基于 FufuLauncher 原项目（MIT License）继续维护。

- 最新版下载：https://github.com/csk-GH/FufuLauncher/releases/latest
- 更新清单（GitHub Pages）：https://csk-gh.github.io/FufuLauncher/Update.json
- 更新说明：https://csk-gh.github.io/FufuLauncher/Update.html
- 公告配置：https://csk-gh.github.io/FufuLauncher/announcement.json
- 问题反馈：https://github.com/csk-GH/FufuLauncher/issues

## 最新版 v1.7.3.4

- 遥测接入维护者的 Sentry 项目，只有用户主动开启“使用遥测”才启用；支持离线缓存、下次联网重试。
- 性能追踪采样 5%，性能分析 0%，不发送默认 PII。
- 更新通道继续使用本仓库的 GitHub Releases / Pages，更新器用 Update.json 里的 SHA-256 校验安装包。
- 安装包：FufuLauncher_Setup_v1.7.3.4.exe（见 Releases）。
- 源码：仓库根目录（完整源码）；同时保留源码压缩包附件。
- 说明：安装包目前未做 Authenticode 签名，更新器使用 Update.json 里的 SHA-256 校验。

## 从源码构建

需要 Windows、.NET SDK 8 和 Inno Setup 6。构建工作流位于 `.github/workflows/build-release.yml`。

## Code signing policy

Free code signing provided by [SignPath.io](https://about.signpath.io), certificate by [SignPath Foundation](https://signpath.org).

详细团队角色、签名流程和隐私政策链接见 [CODE_SIGNING_POLICY.md](CODE_SIGNING_POLICY.md)。
