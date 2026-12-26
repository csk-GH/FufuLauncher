# FufuLauncher（Silent Orbit 自维护更新仓库）

这里是 Silent Orbit 接手维护的芙芙启动器源码与发布仓库。本仓库基于 FufuLauncher 原项目（MIT License）继续维护。

- 最新版下载：https://github.com/csk-GH/FufuLauncher/releases/latest
- 更新清单（GitHub Pages）：https://csk-gh.github.io/FufuLauncher/Update.json
- 更新说明：https://csk-gh.github.io/FufuLauncher/Update.html
- 公告配置：https://csk-gh.github.io/FufuLauncher/announcement.json
- 问题反馈：https://github.com/csk-GH/FufuLauncher/issues
- 用户交流群（QQ）：原神交流群 **1137913746** · [点击加入群聊](https://qm.qq.com/q/bdjqhghl7y)

## 最新版 v1.7.3.8

- **轻量插件改为自托管**：改为从本仓库 GitHub Pages / GitHub Release 下载，修复原作者插件仓库被删除后轻量模式下载失败/404 的问题。
- 插件商城新增「显示全队技能CD」1.1.8（风间千雪）和「自动拾取」7.3.0（花生）；第三方插件请自行判断是否使用。
- 其他功能沿用 v1.7.3.7，包括 DLSS5 v1.3 在 RTX 40 系上的实验性兼容支持。
- 安装包：FufuLauncher_Setup_v1.7.3.8.exe（见 Releases）。安装包目前未做 Authenticode 签名，更新器使用 Update.json 里的 SHA-256 校验文件完整性。
- 完整更新说明：https://csk-gh.github.io/FufuLauncher/Update.html

## 用户交流群

原神交流群：**1137913746**

点击链接加入群聊：https://qm.qq.com/q/bdjqhghl7y

<img src="docs/qq-group.jpg" alt="原神交流群二维码" width="260">

## 从源码构建

需要 Windows、.NET SDK 8 和 Inno Setup 6。构建工作流位于 `.github/workflows/build-release.yml`。

## Code signing policy

当前 v1.7.3.8 安装包**尚未进行 Authenticode 数字签名**；SignPath 免费签名目前只是申请/接入计划，尚未生效。更新器使用 `Update.json` 中的 SHA-256 确认文件与更新清单一致，这不等于数字签名或文件安全证明。

详细团队角色、签名流程和隐私政策链接见 [CODE_SIGNING_POLICY.md](CODE_SIGNING_POLICY.md)。
