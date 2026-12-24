# FufuLauncher（Silent Orbit 自维护更新仓库）

这里是 Silent Orbit 接手维护的芙芙启动器源码与发布仓库。本仓库基于 FufuLauncher 原项目（MIT License）继续维护。

- 最新版下载：https://github.com/csk-GH/FufuLauncher/releases/latest
- 更新清单（GitHub Pages）：https://csk-gh.github.io/FufuLauncher/Update.json
- 更新说明：https://csk-gh.github.io/FufuLauncher/Update.html
- 公告配置：https://csk-gh.github.io/FufuLauncher/announcement.json
- 问题反馈：https://github.com/csk-GH/FufuLauncher/issues
- 用户交流群（QQ）：原神交流群 **1137913746** · [点击加入群聊](https://qm.qq.com/q/bdjqhghl7y)

## 最新版 v1.7.3.6（同版本修订）

- 插件商城新增从 GitHub Release（多线程分段下载）或原作者 Google Drive 下载 DLSS5 的方式，可自行选择保存文件夹。
- 插件管理的 DLSS5 卡片和普通插件统一；总开关“启动游戏时加载插件”关闭时不加载任何插件，打开并启用 DLSS5 后走 DLSS5 启动链。
- 新解压的 DLSS5 资源包（没有 fps_config.json）也能选择，第一次启动自动初始化。
- 客户端状态修复为显示实际游戏版本 7.3.0。
- 下载量改为软件内成功下载次数（同一设备每天同一插件最多计一次）；GitHub/Google Drive 均可上报。
- 完整 DLSS5 使用教程、Windows 安全中心放行方法和常见问题见 https://csk-gh.github.io/FufuLauncher/Update.html
- 安装包：FufuLauncher_Setup_v1.7.3.6.exe（见 Releases）。安装包目前未做 Authenticode 签名，更新器使用 Update.json 里的 SHA-256 校验。
- 版本号仍是 1.7.3.6，旧版 1.7.3.6 不会收到自动更新提示，需要手动下载同版本修订包覆盖安装。

## 用户交流群

原神交流群：**1137913746**

点击链接加入群聊：https://qm.qq.com/q/bdjqhghl7y

<img src="docs/qq-group.jpg" alt="原神交流群二维码" width="260">

## 从源码构建

需要 Windows、.NET SDK 8 和 Inno Setup 6。构建工作流位于 `.github/workflows/build-release.yml`。

## Code signing policy

Free code signing provided by [SignPath.io](https://about.signpath.io), certificate by [SignPath Foundation](https://signpath.org).

详细团队角色、签名流程和隐私政策链接见 [CODE_SIGNING_POLICY.md](CODE_SIGNING_POLICY.md)。
