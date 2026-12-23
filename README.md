# FufuLauncher（Silent Orbit 自维护更新仓库）

这里是 Silent Orbit 接手维护的芙芙启动器更新与发布仓库。

- 最新版下载：https://github.com/csk-GH/FufuLauncher/releases/latest
- 更新清单（GitHub Pages）：https://csk-gh.github.io/FufuLauncher/Update.json
- 更新说明：https://csk-gh.github.io/FufuLauncher/Update.html
- 公告配置：https://csk-gh.github.io/FufuLauncher/announcement.json
- 问题反馈：https://github.com/csk-GH/FufuLauncher/issues

## 最新版 v1.7.3.3

- 遥测接入维护者的 Sentry 项目，只有用户主动开启“使用遥测”才启用；支持离线缓存、下次联网重试。
- 性能追踪采样 5%，性能分析 0%，不发送默认 PII。
- 更新通道继续使用本仓库的 GitHub Releases / Pages，更新器用 Update.json 里的 SHA-256 校验安装包。
- 安装包：FufuLauncher_Setup_v1.7.3.3.exe（见 Releases）。
- 源码压缩包：FufuLauncher-Source-v1.7.3.3.zip（见同一个 Release）。
- 说明：安装包未做 Authenticode 签名；用户协议/隐私政策离线版仍待补充。
