# FufuLauncher（Silent Orbit 自维护更新仓库）

这里是 Silent Orbit 接手维护的芙芙启动器源码与发布仓库。本仓库基于 FufuLauncher 原项目（MIT License）继续维护。

- 最新版下载：https://github.com/csk-GH/FufuLauncher/releases/latest
- 更新清单（GitHub Pages）：https://csk-gh.github.io/FufuLauncher/Update.json
- 更新说明：https://csk-gh.github.io/FufuLauncher/Update.html
- 公告配置：https://csk-gh.github.io/FufuLauncher/announcement.json
- 问题反馈：https://github.com/csk-GH/FufuLauncher/issues
- 用户交流群（QQ）：原神交流群 **1137913746** · [点击加入群聊](https://qm.qq.com/q/bdjqhghl7y)

## 最新版 v1.7.3.7

- 完善 DLSS5 v1.3 在 RTX 40 系上的**实验性兼容启动**：使用原版 v1.3 脚本的 `-NrProfile rtx30` 显式参数，自动应用 RTX 30 Profile，避免卡在 CMD 的 `GPU profile:` 输入提示。
- RTX 30 / RTX 50 系继续使用资源包原有自动 Profile 识别流程；RTX 40 系不承诺稳定性，未知显卡不会被强制套用 30 Profile。
- 不需要更换已经下载的 DLSS5 v1.3 资源包；其他功能沿用 v1.7.3.6。
- DLSS5 资源包初始化增加 30 秒超时和明确错误提示，不再无限等待。
- 安装包：FufuLauncher_Setup_v1.7.3.7.exe（见 Releases）。安装包目前未做 Authenticode 签名，更新器使用 Update.json 里的 SHA-256 校验文件完整性。
- 完整更新说明：https://csk-gh.github.io/FufuLauncher/Update.html

## 用户交流群

原神交流群：**1137913746**

点击链接加入群聊：https://qm.qq.com/q/bdjqhghl7y

<img src="docs/qq-group.jpg" alt="原神交流群二维码" width="260">

## 从源码构建

需要 Windows、.NET SDK 8 和 Inno Setup 6。构建工作流位于 `.github/workflows/build-release.yml`。

## Code signing policy

当前 v1.7.3.7 安装包**尚未进行 Authenticode 数字签名**；SignPath 免费签名目前只是申请/接入计划，尚未生效。更新器使用 `Update.json` 中的 SHA-256 确认文件与更新清单一致，这不等于数字签名或文件安全证明。

详细团队角色、签名流程和隐私政策链接见 [CODE_SIGNING_POLICY.md](CODE_SIGNING_POLICY.md)。
