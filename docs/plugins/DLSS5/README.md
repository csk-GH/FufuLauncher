# DLSS5 画质增强资源包

这是一个独立资源包，不是直接放进 `Plugins` 即可运行的小型 DLL。

- 作者仓库与下载页：https://github.com/CXP-2024/dlss5_for_genshinimpact
- 当前使用版本：v1.3（RTX 30 / RTX 50，含 RTX 40 说明但未自动验证）
- 需要 Windows 11、NVIDIA 显卡和较新的显卡驱动。
- 作者没有提供现成的 ReShade 中文界面；本维护版在用户本机做了中文翻译和 FufuLauncher 整合。

## 在芙芙启动器中使用

1. 在芙芙启动器的「插件商城 → DLSS5 画质增强 → 安装此插件」中选择下载来源（Silent Orbit 的 GitHub 仓库或原作者 Google Drive）和保存文件夹；启动器会自动下载并校验 SHA-256。
2. 用 7-Zip 解压下载的压缩包（解压密码：`yuanshenqidong`），放到纯英文路径。
3. 在「其他设置 → DLSS5 画质增强」选择解压后的 `DLSS5_GI_Ready` 文件夹。
4. 在「插件」页面打开「DLSS5 画质增强」开关，并确保总开关「启动游戏时加载插件」已打开。
5. 点击「启动游戏」，选择本次目标帧率。

关闭总开关时，不会加载 DLSS5 或任何其他插件。

## 文件位置与校验

完整包约 211 MiB，因为 GitHub 普通文件限制单文件 100MB，所以作为 Release 附件提供，不放在仓库普通目录里。文件校验值：

- 文件名：`DLSS5_GI_Ready_v1.3_PreNR_RTX30_RTX50_20260905.7z`
- 大小：221,201,410 字节
- SHA-256：`95a87bc1b5c981a7afa63e9e18bb68410b1697d3f20108418ac9b7a4050388cf`
