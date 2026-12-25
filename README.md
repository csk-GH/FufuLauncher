# FufuLauncher（Silent Orbit 自维护更新仓库）

这里是 Silent Orbit 接手维护的芙芙启动器源码与发布仓库。本仓库基于 FufuLauncher 原项目（MIT License）继续维护。

- 最新版下载：https://github.com/csk-GH/FufuLauncher/releases/latest
- 更新清单（GitHub Pages）：https://csk-gh.github.io/FufuLauncher/Update.json
- 更新说明：https://csk-gh.github.io/FufuLauncher/Update.html
- 公告配置：https://csk-gh.github.io/FufuLauncher/announcement.json
- 问题反馈：https://github.com/csk-GH/FufuLauncher/issues
- 用户交流群（QQ）：原神交流群 **1137913746** · [点击加入群聊](https://qm.qq.com/q/bdjqhghl7y)

## 最新版 v1.7.3.7

- **DLSS5：RTX 40 系自动使用 RTX 30 Profile（实验性）**。启动器会识别 NVIDIA 显卡系列；30/50 系走资源包官方自动 Profile，40 系不再卡在「Enter 30 or 50」手动输入，改为自动按 30 Profile 准备并启动。
- 启动日志会记录本次使用的 GPU Profile 覆盖结果，便于排查。
- 安装包：FufuLauncher_Setup_v1.7.3.7.exe（见 Releases）。安装包目前未做 Authenticode 签名，更新器使用 Update.json 里的 SHA-256 校验。
- 完整 DLSS5 使用教程、Windows 安全中心放行方法和常见问题见 https://csk-gh.github.io/FufuLauncher/Update.html

### 相对 v1.7.3.6 仍保留的能力

- 插件商城可从 GitHub Release（多线程）或原作者 Google Drive 下载 DLSS5。
- 插件管理中 DLSS5 卡片与普通插件统一；「启动游戏时加载插件」总开关关闭时不加载任何插件。
- 新解压的 DLSS5 资源包（无 fps_config.json）第一次启动可自动初始化。

## 用户交流群

原神交流群：**1137913746**

点击链接加入群聊：https://qm.qq.com/q/bdjqhghl7y

<img src="docs/qq-group.jpg" alt="原神交流群二维码" width="260">

## 从源码构建

需要 Windows、.NET SDK 8 和 Inno Setup 6。构建工作流位于 `.github/workflows/build-release.yml`。

## Code signing policy

Free code signing provided by [SignPath.io](https://about.signpath.io), certificate by [SignPath Foundation](https://signpath.org).

详细团队角色、签名流程和隐私政策链接见 [CODE_SIGNING_POLICY.md](CODE_SIGNING_POLICY.md)。
