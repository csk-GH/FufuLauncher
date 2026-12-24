# 本地修改说明：移除服务器端控制

- 上游仓库：<https://github.com/FufuLauncher/FufuLauncher>
- 基准提交：`1f9e009bb0bd1e3134a608728b40019f5f5742fa`（master，2026-12-21）
- 目的：让启动器不再接受作者服务器下发的限制、封禁或策略，避免被远程停用功能或强制退出。

## 已移除的服务器控制

1. **远程限制 / 强制轻量模式**
   - 原 `Services/Game/ConstraintService.cs` 会定时请求
     `https://fu1.fun/constraint.json` 与 `https://fu1.fun/dialog.json`，
     并可根据服务器结果强制切换轻量插件、禁用主插件。
   - 现在完全不再发起这些请求，`IsRestricted` 恒为 `false`，也不会再写入
     远程策略状态。启动时会清理旧版本遗留的 `ConstraintActive` /
     `ConstraintForced` 标记，并在曾经被强制轻量模式时尝试恢复本地主插件。
   - 同时移除了 `MainWindow` 中每分钟执行的远程限制轮询。

2. **远程封禁 / 强制退出**
   - 原 `Services/UID/BanCheckService.cs` 会请求 `https://fu1.fun/Unlock.json`，
     若本地 UID 命中服务器名单，直接关闭程序并退出（退出码 4）。
   - 整个 `BanCheckService` 已删除；启动流程不再读取 UID 并执行该检查，
     不再有任何“服务器返回 false 就终止启动”的逻辑。

3. **远程插件配置基线**
   - 原 `PluginConfigGuardService` 会从 `https://fufu.skin/config.ini` /
     `https://fu1.fun/config.ini` 下载基线，并由 `PluginConfigGuard`
     用它强制修复本地插件配置。
   - 现在不再下载基线，`PluginConfigGuard` 的校验也被永久禁用，
     服务器无法再通过这份配置间接控制本地插件行为。

4. 对应的服务器地址常量已从 `Constants/ApiEndpoints.cs` 删除：
   `ConstraintStatusUrl`、`ConstraintDialogUrl`、`BanCheckUrl`、
   `PluginConfigIniUrl`、`PluginConfigIniFallbackUrl`。

## 仍然保留的正常联网功能（不属于远程控制）

以下功能会按需访问服务器或 GitHub，但没有服务器强制限制/封禁/退出的能力：

- 启动器更新提示与公告
- 插件商店、插件下载与更新
- 游戏本体更新、官方 API、账号登录
- 云同步（用户主动使用）
- 遥测/插件审计（默认需用户单独同意，可在设置中关闭）
- 手动点击触发的 Mod 信任证书同步

如果需要完全离线或彻底不联系作者服务器，可以继续禁用上述对应服务。

## 构建

上游 `global.json` 要求 .NET SDK `10.0.100`（可向上滚动）。

```powershell
dotnet build FufuLauncher\FufuLauncher.csproj -c Release /p:Platform=x64
```

已在 Windows x64、.NET SDK 10.0.100 下验证构建通过（0 个错误）。

另外修复了上游在 .NET 10 下的 WinRT 源生成器问题：当
`EmitCompilerGeneratedFiles=true` 时，生成的输出目录可能在
`XamlPreCompile` 执行前还不存在，导致 `CS0016`。`FufuLauncher.csproj`
中新增了 `CreateCompilerGeneratedFilesOutputPathBeforeXamlPreCompile`
目标，在 `XamlPreCompile` 前创建该目录。

完整的发布流程还会从 `FufuLauncher.UnlockerIsland` 与
`FufuLauncher.CaptureApp` 仓库获取注入模块和截图程序；只构建本仓库时，
这些外部二进制需要另行准备。
